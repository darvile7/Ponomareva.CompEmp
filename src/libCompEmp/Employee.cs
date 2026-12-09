
namespace libCompEmp;

public class Employee
{
    public int Id { get; private set; }

    public string Name { get; set; }

    public int CompanyId { get; set; }

    public Company? Company { get; set; }

    public Employee(string name, int id, int companyId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Имя сотрудника не может быть пустым.",
                nameof(name));
        }

        Id = id;
        Name = name;
        CompanyId = companyId;
    }

    public Employee(string name, int id, Company company)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Имя сотрудника не может быть пустым.",
                nameof(name));
        }

        if (company == null)
        {
            throw new ArgumentNullException(nameof(company));
        }

        Id = id;
        Name = name;
        CompanyId = company.Id;
        Company = company;
    }
}
