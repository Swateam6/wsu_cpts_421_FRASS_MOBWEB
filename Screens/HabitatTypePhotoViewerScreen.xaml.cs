namespace MOBWEB_TEST.Screens;

public partial class HabitatTypePhotoViewerScreen : ContentPage
{
    public HabitatTypePhotoViewerScreen(string slotName, string photoPath)
    {
        InitializeComponent();
        TitleLabel.Text = $"{slotName} Photo";
        PhotoImage.Source = ImageSource.FromFile(photoPath);
    }

    private async void OnCloseClicked(object? sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}
