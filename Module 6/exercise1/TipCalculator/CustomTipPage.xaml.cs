namespace TipCalculator;

public partial class CustomTipPage : ContentPage
{
    private List<string> history = new();

    public CustomTipPage()
    {
        InitializeComponent();

        billInput.TextChanged += (s, e) =>
            CalculateTip(false, false);

        taxInput.TextChanged += (s, e) =>
            CalculateTip(false, false);

        roundDown.Clicked += (s, e) =>
            CalculateTip(false, true);

        roundUp.Clicked += (s, e) =>
            CalculateTip(true, false);

        tipPercentSlider.ValueChanged += (s, e) =>
        {
            double pct = Math.Round(e.NewValue);

            tipPercent.Text = $"{pct}%";

            CalculateTip(false, false);
        };
    }

    void CalculateTip(bool roundUpValue, bool roundDownValue)
    {
        if (!double.TryParse(billInput.Text, out double bill))
            return;

        if (bill <= 0)
            return;

        double percent = Math.Round(tipPercentSlider.Value);

        double tip = bill * percent / 100;

        double taxPercent = 0;

        double.TryParse(taxInput.Text, out taxPercent);

        double tax = bill * taxPercent / 100;

        double total = bill + tip + tax;

        if (roundUpValue)
        {
            total = Math.Ceiling(total);
            tip = total - bill;
        }

        if (roundDownValue)
        {
            total = Math.Floor(total);
            tip = total - bill;
        }

        tipOutput.Text = tip.ToString("C");

        totalOutput.Text = total.ToString("C");

        string record =
            $"—чЄт: {bill:C} | „аевые: {tip:C} | »того: {total:C}";

        history.Insert(0, record);

        if (history.Count > 10)
            history.RemoveAt(history.Count - 1);

        historyList.ItemsSource = null;
        historyList.ItemsSource = history;
    }

    void OnNormalTip(object sender, EventArgs e)
    {
        tipPercentSlider.Value = 15;
    }

    void OnGenerousTip(object sender, EventArgs e)
    {
        tipPercentSlider.Value = 20;
    }
}