using MOBWEB_TEST.Services;

namespace MOBWEB_TEST
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new AppShell());
            window.Created += async (s, e) => { if (await AuthService.IsLoggedInAsync()) Presence.Start(); };
            window.Resumed += async (s, e) => { if (await AuthService.IsLoggedInAsync()) Presence.Start(); };
            window.Stopped += (s, e) => Presence.Stop();
            return window;
        }
    }
}