namespace WeatherClient;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void btnRefresh_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtPostalCode.Text))
        {
            await DisplayAlert(
                "Error",
                "Enter postal code",
                "OK");

            return;
        }
        btnRefresh.IsEnabled = false;
        actIsBusy.IsRunning = true;

        BindingContext = await Services.WeatherServer.GetWeather(txtPostalCode.Text);

        btnRefresh.IsEnabled = true;
        actIsBusy.IsRunning = false;
    }
    private void btnClear_Clicked(object sender, EventArgs e)
    {
        txtPostalCode.Text = string.Empty;
        BindingContext = null;
    }
}
