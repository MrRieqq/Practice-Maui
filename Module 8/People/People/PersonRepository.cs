using SQLite;
using People.Models;
using System.Threading.Tasks;

namespace People;

public class PersonRepository
{
    string _dbPath;

    public string StatusMessage { get; set; }

    private SQLiteAsyncConnection conn;

    private async Task Init()
    {
        if (conn != null)
            return;

        conn = new SQLiteAsyncConnection(_dbPath);

        await conn.CreateTableAsync<Person>();
    }

    public PersonRepository(string dbPath)
    {
        _dbPath = dbPath;
    }

    public async Task AddNewPerson(string name)
    {
        int result = 0;

        try
        {
            await Init();

            // basic validation to ensure a name was entered
            if (string.IsNullOrEmpty(name))
                throw new Exception("Введите имя");

            result = await conn.InsertAsync(
                new Person
                {
                    Name = name
                });

            StatusMessage = $"{result} запись(ей) добавлено";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Ошибка добавления: {ex.Message}";
        }
    }

    public async Task<List<Person>> GetAllPeople()
    {
        try
        {
            await Init();

            return await conn
                .Table<Person>()
                .ToListAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Ошибка получения данных: {ex.Message}";
        }

        return new List<Person>();
    }
    public async Task DeletePerson(int id)
    {
        await Init();

        await conn.Table<Person>()
            .DeleteAsync(x => x.Id == id);

        StatusMessage = "Запись удалена";
    }

    public async Task<List<Person>> SearchPeople(string searchText)
    {
        await Init();

        return await conn.Table<Person>()
            .Where(x => x.Name.Contains(searchText))
            .ToListAsync();
    }
}