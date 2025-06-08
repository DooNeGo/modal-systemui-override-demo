namespace modal_systemui_override_demo;

public sealed partial class MainPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnCounterClicked(object sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new MainPage());
    }
}