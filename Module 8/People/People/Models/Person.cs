using SQLite;

namespace People.Models;

[Table("people")]
public class Person
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(250), Unique]
    public string Name { get; set; }

    public string CreatedDate { get; set; } =
        DateTime.Now.ToString("dd.MM.yyyy HH:mm");
}