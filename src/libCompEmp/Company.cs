
namespace libCompEmp;

public class Company
{
    public int Id { get; private set; }

    public string Name { get; set; }

    public List<Employee> Employees { get; set; }

    public Company(string name, int id)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Название компании не может быть пустым.",
                nameof(name));
        }

        Id = id;
        Name = name;
        Employees = new List<Employee>();
    }
}
