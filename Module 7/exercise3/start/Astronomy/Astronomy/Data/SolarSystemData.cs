namespace Astronomy;

public static class SolarSystemData
{
    public static AstronomicalBody Sun = new()
    {
        Name = "Солнце",
        Mass = "1.9855×10³⁰ кг",
        Circumference = "4 379 000 км",
        Diameter = "1 392 700 км",
        Age = "4.57 млрд лет",
        Description = "Звезда в центре Солнечной системы.",
        EmojiIcon = "☀️"
    };

    public static AstronomicalBody Earth = new()
    {
        Name = "Земля",
        Mass = "5.972×10²⁴ кг",
        Circumference = "40 075 км",
        Diameter = "12 742 км",
        Age = "4.54 млрд лет",
        Description = "Единственная известная планета с жизнью.",
        EmojiIcon = "🌍"
    };

    public static AstronomicalBody Moon = new()
    {
        Name = "Луна",
        Mass = "7.342×10²² кг",
        Circumference = "10 921 км",
        Diameter = "3 474 км",
        Age = "4.53 млрд лет",
        Description = "Естественный спутник Земли.",
        EmojiIcon = "🌕"
    };

    public static AstronomicalBody HalleysComet = new()
    {
        Name = "Комета Галлея",
        Mass = "2.2×10¹⁵ кг",
        Circumference = "11 км",
        Diameter = "15 км",
        Age = "4.6 млрд лет",
        Description = "Появляется возле Земли примерно раз в 76 лет.",
        EmojiIcon = "☄️"
    };
}
