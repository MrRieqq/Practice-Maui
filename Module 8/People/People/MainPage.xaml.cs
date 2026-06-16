using People.Models;

namespace People;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    public async void OnNewButtonClicked(object sender, EventArgs args)
    {
        await App.PersonRepo.AddNewPerson(newPerson.Text);

        statusMessage.Text = App.PersonRepo.StatusMessage;

        newPerson.Text = "";

        peopleList.ItemsSource =
            await App.PersonRepo.GetAllPeople();
    }

    public async void OnGetButtonClicked(object sender, EventArgs args)
    {
        peopleList.ItemsSource =
            await App.PersonRepo.GetAllPeople();
    }

    public async void OnSearchTextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        peopleList.ItemsSource =
            await App.PersonRepo.SearchPeople(e.NewTextValue ?? "");
    }

    public async void OnDeleteClicked(
        object sender,
        EventArgs e)
    {
        Button btn = (Button)sender;

        int id = (int)btn.CommandParameter;

        await App.PersonRepo.DeletePerson(id);

        peopleList.ItemsSource =
            await App.PersonRepo.GetAllPeople();

        statusMessage.Text =
            App.PersonRepo.StatusMessage;
    }
}