namespace Astronomy.Pages;

[QueryProperty(nameof(AstroName), "astroName")]
public partial class AstronomicalBodyPage : ContentPage
{
    string astroName;

    private AstronomicalBody currentBody;

    public string AstroName
    {
        get => astroName;
        set
        {
            astroName = value;
            UpdateAstroBodyUI(astroName);
        }
    }

    public AstronomicalBodyPage()
    {
        InitializeComponent();
    }
    void UpdateAstroBodyUI(string astroName)
    {
        currentBody = FindAstroData(astroName);

        Title = currentBody.Name;

        lblIcon.Text = currentBody.EmojiIcon;
        lblName.Text = currentBody.Name;
        lblMass.Text = currentBody.Mass;
        lblCircumference.Text = currentBody.Circumference;
        lblAge.Text = currentBody.Age;
    }

    AstronomicalBody FindAstroData(string astronomicalBodyName)
    {
        return astronomicalBodyName switch
        {
            "comet" => SolarSystemData.HalleysComet,
            "earth" => SolarSystemData.Earth,
            "moon" => SolarSystemData.Moon,
            "sun" => SolarSystemData.Sun,
            _ => throw new ArgumentException()
        };
    }
    private async void OnFactClicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Интересный факт",
            currentBody.Description,
            "OK");
    }
}