namespace Notes;

public partial class MainPage : ContentPage
{
    string _fileName =
        Path.Combine(FileSystem.AppDataDirectory, "notes.txt");

    public MainPage()
    {
        InitializeComponent();

        if (File.Exists(_fileName))
        {
            editor.Text = File.ReadAllText(_fileName);

            saveDateLabel.Text =
                $"Последнее сохранение: {File.GetLastWriteTime(_fileName):dd.MM.yyyy HH:mm}";
        }

        UpdateCounter();
    }

    private void Editor_TextChanged(object sender, TextChangedEventArgs e)
    {
        UpdateCounter();

        // Автосохранение
        File.WriteAllText(_fileName, editor.Text ?? "");
    }

    private void UpdateCounter()
    {
        charCounter.Text =
            $"Символов: {editor.Text?.Length ?? 0}";
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        File.WriteAllText(_fileName, editor.Text ?? "");

        saveDateLabel.Text =
            $"Последнее сохранение: {DateTime.Now:dd.MM.yyyy HH:mm}";

        await DisplayAlert("Успех",
            "Заметка сохранена",
            "OK");
    }

    void OnClearButtonClicked(object sender, EventArgs e)
    {
        editor.Text = string.Empty;
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        bool result = await DisplayAlert(
            "Удаление",
            "Удалить заметку?",
            "Да",
            "Нет");

        if (!result)
            return;

        if (File.Exists(_fileName))
        {
            File.Delete(_fileName);
        }

        editor.Text = string.Empty;
        saveDateLabel.Text =
            "Последнее сохранение: нет";
    }
}