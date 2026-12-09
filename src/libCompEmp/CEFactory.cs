
namespace libCompEmp;

public class CEFactory : IDisposable
{
    private readonly Repository _repo;
    private bool _disposed;

    public CEFactory(Repository repo)
    {
        _repo = repo ?? throw new ArgumentNullException(nameof(repo));
    }

    public Company CreateCompany(string name)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        int id = _repo.Context.Companies.Count == 0
            ? 1
            : _repo.Context.Companies.Max(c => c.Id) + 1;

        Company company = new Company(name, id);

        _repo.Context.Companies.Add(company);

        return company;
    }

    public Employee CreateEmployee(string name, int companyId)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        Company? company = _repo.Context.Companies
            .FirstOrDefault(c => c.Id == companyId);

        if (company == null)
        {
            throw new ArgumentException(
                "Компания с указанным идентификатором не найдена.",
                nameof(companyId));
        }

        int id = company.Employees.Count == 0
            ? 1
            : company.Employees.Max(e => e.Id) + 1;

        Employee employee = new Employee(name, id, companyId);

        company.Employees.Add(employee);

        return employee;
    }

    public Employee CreateEmployee(string name, Company company)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (company == null)
        {
            throw new ArgumentNullException(nameof(company));
        }

        int id = company.Employees.Count == 0
            ? 1
            : company.Employees.Max(e => e.Id) + 1;

        Employee employee = new Employee(name, id, company);

        company.Employees.Add(employee);

        return employee;
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _disposed = true;
        }
    }
}
