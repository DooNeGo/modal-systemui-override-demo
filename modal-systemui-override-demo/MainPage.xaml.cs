namespace modal_systemui_override_demo;

public sealed partial class MainPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnCounterClicked(object sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new NavigationPage(new MainPage()));
    }
    
    private void Button_OnClicked(object? sender, EventArgs e)
    {
        Application.Current?.UserAppTheme = Application.Current.UserAppTheme is AppTheme.Light
            ? AppTheme.Dark : AppTheme.Light;
    }
}