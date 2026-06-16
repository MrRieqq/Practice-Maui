namespace Notes;

public partial class MainPage : ContentPage
{
    string _fileName = Path.Combine(FileSystem.AppDataDirectory, "notes.txt");

    public MainPage()
    {
        InitializeComponent();

        if (File.Exists(_fileName))
        {
            editor.Text = File.ReadAllText(_fileName);
        }

    }
    void Editor_TextChanged(object sender, TextChangedEventArgs e)
    {
        charCountLabel.Text = $"Символов: {editor.Text?.Length ?? 0}";
    }
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        File.WriteAllText(_fileName, editor.Text);

        await DisplayAlert(
            "Сохранение",
            "Заметка успешно сохранена",
            "OK");
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        bool answer = await DisplayAlert(
            "Удаление",
            "Удалить заметку?",
            "Да",
            "Нет");

        if (!answer)
            return;

        if (File.Exists(_fileName))
        {
            File.Delete(_fileName);
        }

        editor.Text = string.Empty;
    }
    void OnClearButtonClicked(object sender, EventArgs e)
    {
        editor.Text = string.Empty;
    }
}