namespace Phoneword
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
        string? translatedNumber;
        List<string> history = new();

        private void OnTranslate(object sender, EventArgs e)
        {
            string enteredNumber = PhoneNumberText.Text;
            translatedNumber = PhonewordTranslator.ToNumber(enteredNumber);

            if (!string.IsNullOrEmpty(translatedNumber))
            {
                CallButton.IsEnabled = true;
                CallButton.Text = "Позвонить: " + translatedNumber;

                history.Add($"{enteredNumber} → {translatedNumber}");
                HistoryLabel.Text = string.Join("\n", history.TakeLast(5));
            }
            else
            {
                CallButton.IsEnabled = false;
                CallButton.Text = "Позвонить";
            }
        }
        void PhoneNumberText_TextChanged(object sender, TextChangedEventArgs e)
        {
            CountLabel.Text = $"Символов: {PhoneNumberText.Text?.Length ?? 0}";
        }
        async void OnCall(object sender, System.EventArgs e)
        {

            if (await this.DisplayAlertAsync(
               "Подтверждение звонка",
               "Позвонить по номеру " + translatedNumber + "?",
               "Да",
               "Нет"))
            {
                try
                {
                    if (PhoneDialer.Default.IsSupported && !string.IsNullOrWhiteSpace(translatedNumber))
                        PhoneDialer.Default.Open(translatedNumber);
                }
                catch (ArgumentNullException)
                {
                    await DisplayAlertAsync("Ошибка", "Некорректный номер телефона.", "OK");
                }
                catch (Exception)
                {
                    // Произошла другая ошибка.
                    await DisplayAlertAsync("Ошибка", "Не удалось выполнить звонок.", "OK");
                }
            }

        }
    }
}
