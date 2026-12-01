using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using System.Net;

namespace MOBWEB_TEST.Services
{
    public class AuthService
    {
        // go to website and back
        #if DEBUG
        const string BaseUrl = "http://localhost:62776";
        #else
        const string BaseUrl = "https://frass.forest-econometrics.com";
        #endif
        const string CallbackUrl = "frassapp://callback";
        const string ApiPath = "/FlexCruiser";
        static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(30) };

        public enum LoginResult { Success, Cancelled, Failed, NetworkError }
        public enum UploadResult { Success, NotLoggedIn, Failed, NetworkError }


        /// <summary>
        /// UPLOAD
        /// </summary>
        
        // longer time for uploads
        static readonly HttpClient UploadHttp = new() { Timeout = TimeSpan.FromMinutes(5) };
        public static async Task<UploadResult> UploadDatabaseAsync(string dbPath)
        {
            System.Diagnostics.Debug.WriteLine($"UPLOAD path: {dbPath} exists: {File.Exists(dbPath)}");
            if (!File.Exists(dbPath)) return UploadResult.Failed;

            // create temp with .db file extension
            string name = $"FlexCruiser_{DateTime.Now:yyyyMMdd_HHmm}.db";
            string snapshot = Path.Combine(FileSystem.CacheDirectory, "upload_" + name);

            try
            {
                File.Copy(dbPath, snapshot, true);

                for (int attempt = 0; attempt < 2; attempt++)
                {
                    var token = await GetAccessTokenAsync();
                    if (string.IsNullOrEmpty(token)) return UploadResult.NotLoggedIn;

                    
                    using var req = new HttpRequestMessage(HttpMethod.Post, $"{BaseUrl}{ApiPath}/MobileUpload.ashx");
                    req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    req.Headers.Add("X-File-Name", Uri.EscapeDataString(name));
                    req.Content = new StreamContent(File.OpenRead(snapshot));
                    req.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

                    using var resp = await UploadHttp.SendAsync(req);
                    if (resp.IsSuccessStatusCode) return UploadResult.Success;

                    // retry if timeout or network error
                    if ((int)resp.StatusCode == 401)
                    {
                        if (!await RefreshAsync()) return UploadResult.NotLoggedIn;
                        continue;
                    }
                    var body = await resp.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"UPLOAD FAILED: {(int)resp.StatusCode} {body}");
                    return UploadResult.Failed;
                }
                return UploadResult.Failed;
            }
            catch (HttpRequestException ex) { System.Diagnostics.Debug.WriteLine($"UPLOAD HTTP ERROR: {ex}"); return UploadResult.NetworkError; }
            catch (TaskCanceledException ex) { System.Diagnostics.Debug.WriteLine($"UPLOAD TIMEOUT: {ex}"); return UploadResult.NetworkError; }
            catch (IOException ex) { System.Diagnostics.Debug.WriteLine($"UPLOAD IO ERROR: {ex}"); return UploadResult.Failed; }
            finally
            {
                try { File.Delete(snapshot); } catch { }
            }
        }

        /// <summary>
        /// DOWNLOAD
        /// </summary>
        public enum CruiseFetchResult { Success, NotLoggedIn, NoCruiseAvailable, Failed, NetworkError }
        const string PackagePath = "/MobilePackage.ashx";

        // bearer token, one 401 -> refresh -> retry; null means not logged in
        static async Task<HttpResponseMessage?> SendAuthorizedAsync(Func<HttpRequestMessage> build)
        {
            for (int attempt = 0; attempt < 2; attempt++)
            {
                var token = await GetAccessTokenAsync();
                if (string.IsNullOrEmpty(token)) return null;

                var req = build();
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                var resp = await Http.SendAsync(req);
                if (resp.StatusCode != HttpStatusCode.Unauthorized) return resp;

                resp.Dispose();
                if (!await RefreshAsync()) return null;
            }
            return null;
        }

        public static async Task<(CruiseFetchResult Result, string? Json)> FetchCruisePackageAsync()
        {
            try
            {
                // no ?new=1: always returns the newest package, even after it was received once,
                // so the preview can be repeated
                using var resp = await SendAuthorizedAsync(() =>
                    new HttpRequestMessage(HttpMethod.Get, $"{BaseUrl}{ApiPath}{PackagePath}"));

                if (resp == null) return (CruiseFetchResult.NotLoggedIn, null);
                if (resp.StatusCode == HttpStatusCode.NoContent) return (CruiseFetchResult.NoCruiseAvailable, null);
                if (!resp.IsSuccessStatusCode) return (CruiseFetchResult.Failed, null);
                return (CruiseFetchResult.Success, await resp.Content.ReadAsStringAsync());
            }
            catch (HttpRequestException) { return (CruiseFetchResult.NetworkError, null); }
            catch (TaskCanceledException) { return (CruiseFetchResult.NetworkError, null); }
        }
        public static async Task<bool> AckCruisePackageAsync(string packageId)
        {
            try
            {
                using var resp = await SendAuthorizedAsync(() => new HttpRequestMessage(HttpMethod.Post,
                    $"{BaseUrl}{ApiPath}{PackagePath}?packageId={Uri.EscapeDataString(packageId)}"));
                return resp != null && resp.IsSuccessStatusCode;
            }
            catch (HttpRequestException) { return false; }
            catch (TaskCanceledException) { return false; }
        }
        /// <summary>
        /// LOGIN/LOGOUT
        /// </summary>

        public async Task<LoginResult> LoginAsync()
        {
            //generate a random code verifier and challenge for proof key code exchange (used in oauth for login)
            string verifier = Base64Url(RandomNumberGenerator.GetBytes(32));
            string challenge = Base64Url(SHA256.HashData(Encoding.ASCII.GetBytes(verifier)));
            string state = Base64Url(RandomNumberGenerator.GetBytes(16));

            var loginUri = new Uri(
                $"{BaseUrl}/default.aspx?mobile=1" +
                $"&code_challenge={challenge}" +
                $"&state={state}");

            // opens android custom tab (add ios later) and waits for the callback url to be called
            WebAuthenticatorResult authResult;
            try
            {
                authResult = await WebAuthenticator.Default.AuthenticateAsync(
                    new WebAuthenticatorOptions
                    {
                        Url = loginUri,
                        CallbackUrl = new Uri(CallbackUrl)
                    });
            }
            catch (TaskCanceledException)
            {
                return LoginResult.Cancelled; // user closed the browser
            }

            //check that response is valid and contains the code and state we sent
            if (!authResult.Properties.TryGetValue("state", out var returnedState) || returnedState != state)
                return LoginResult.Failed;

            if (!authResult.Properties.TryGetValue("code", out var code) || string.IsNullOrEmpty(code))
                return LoginResult.Failed;

            //get a token from the website with the code and verifier
            // check and save only if valid then return success
            try
            {
                var response = await Http.PostAsync($"{BaseUrl}{ApiPath}/MobileToken.ashx",
                    new FormUrlEncodedContent(new Dictionary<string, string>
                    {
                        ["grant_type"] = "authorization_code",
                        ["code"] = code,
                        ["code_verifier"] = verifier
                    }));

                if (!response.IsSuccessStatusCode)
                    return LoginResult.Failed;

                var tokens = await response.Content.ReadFromJsonAsync<TokenResponse>();
                if (tokens?.AccessToken == null || tokens.User == null)
                    return LoginResult.Failed;

                await SaveSessionAsync(tokens);
                return LoginResult.Success;
            }
            catch (HttpRequestException)
            {
                return LoginResult.NetworkError;
            }
            catch (TaskCanceledException) // HttpClient timeout
            {
                return LoginResult.NetworkError;
            }
        }

        public static async Task<bool> SendHeartbeatAsync()
        {
            try
            {
                for (int attempt = 0; attempt < 2; attempt++)
                {
                    var token = await GetAccessTokenAsync();
                    if (string.IsNullOrEmpty(token)) return false;

                    var req = new HttpRequestMessage(HttpMethod.Post, $"{BaseUrl}{ApiPath}/MobileHeartbeat.ashx");
                    req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    req.Headers.Add("X-Device-Model", $"{DeviceInfo.Current.Manufacturer} {DeviceInfo.Current.Model}");

                    var resp = await Http.SendAsync(req);
                    if (resp.IsSuccessStatusCode) return true;

                    // 401 = access token expired: refresh once and retry
                    if ((int)resp.StatusCode != 401 || !await RefreshAsync()) return false;
                }
            }
            catch (HttpRequestException) { }
            catch (TaskCanceledException) { }
            return false;
        }

        static async Task<bool> RefreshAsync()
        {
            var refresh = await SecureStorage.Default.GetAsync("refresh_token");
            if (string.IsNullOrEmpty(refresh)) return false;

            var resp = await Http.PostAsync($"{BaseUrl}{ApiPath}/MobileToken.ashx",
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["grant_type"] = "refresh_token",
                    ["refresh_token"] = refresh
                }));
            if (!resp.IsSuccessStatusCode) return false;

            var t = await resp.Content.ReadFromJsonAsync<TokenResponse>();
            if (t?.AccessToken == null) return false;

            await SecureStorage.Default.SetAsync("access_token", t.AccessToken);
            await SecureStorage.Default.SetAsync("access_expires_utc",
                DateTime.UtcNow.AddSeconds(t.ExpiresIn).ToString("O"));
            return true;
        }

        // Tells the server to revoke this session (so the web indicator goes grey), then clears local storage
        public static async Task LogoutAsync()
        {
            try
            {
                var token = await GetAccessTokenAsync();
                if (!string.IsNullOrEmpty(token))
                {
                    var req = new HttpRequestMessage(HttpMethod.Delete, $"{BaseUrl}{ApiPath}/MobileHeartbeat.ashx");
                    req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    await Http.SendAsync(req);
                }
            }
            catch { /* best effort */ }
            Logout();
        }

        static async Task SaveSessionAsync(TokenResponse t)
        {
            await SecureStorage.Default.SetAsync("access_token", t.AccessToken!);
            await SecureStorage.Default.SetAsync("refresh_token", t.RefreshToken ?? "");
            await SecureStorage.Default.SetAsync("access_expires_utc",
                DateTime.UtcNow.AddSeconds(t.ExpiresIn).ToString("O"));
            await SecureStorage.Default.SetAsync("user_id", t.User!.Id.ToString());
        }

        public static async Task<string?> GetAccessTokenAsync() =>
            await SecureStorage.Default.GetAsync("access_token");

        public static async Task<bool> IsLoggedInAsync() =>
            !string.IsNullOrEmpty(await SecureStorage.Default.GetAsync("refresh_token"));

        public static void Logout() => SecureStorage.Default.RemoveAll();

        static string Base64Url(byte[] bytes) =>
            Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

        // JSON models matching MobileToken.ashx
        class TokenResponse
        {
            [JsonPropertyName("access_token")] public string? AccessToken { get; set; }
            [JsonPropertyName("refresh_token")] public string? RefreshToken { get; set; }
            [JsonPropertyName("expires_in")] public int ExpiresIn { get; set; }
            [JsonPropertyName("user")] public UserInfo? User { get; set; }
        }

        class UserInfo
        {
            [JsonPropertyName("id")] public int Id { get; set; }
        }
    }
}