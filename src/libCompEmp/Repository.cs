namespace libCompEmp;

public class Repository : IRepository
{
    private CEFactory? _factory;

    public ApplicationContext Context { get; }

    public Repository(ApplicationContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void FactoryRegistration(CEFactory factory)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
    }

    public Company? AddCompany(string companyName)
    {
        if (_factory == null)
        {
            return null;
        }

        return _factory.CreateCompany(companyName);
    }

    public int AddCompanies(List<Company> companieslist)
    {
        if (companieslist == null || _factory == null)
        {
            return 0;
        }

        int addedCount = 0;
        foreach (var company in companieslist)
        {
            if (company != null && !string.IsNullOrWhiteSpace(company.Name))
            {
                _factory.CreateCompany(company.Name);
                addedCount++;
            }
        }

        return addedCount;
    }

    public Company? UpdateCompany(Company company)
    {
        if (company == null)
        {
            return null;
        }

        var existingCompany = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
        if (existingCompany == null)
        {
            return null;
        }

        existingCompany.Name = company.Name;
        return existingCompany;
    }

    public void RemoveCompany(Company company)
    {
        if (company == null)
        {
            return;
        }

        var existingCompany = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
        if (existingCompany != null)
        {
            Context.Companies.Remove(existingCompany);
        }
    }

    public IEnumerable<Company> GetCompanies()
    {
        return Context.Companies;
    }

    public Company? GetCompany(int id)
    {
        return Context.Companies.FirstOrDefault(c => c.Id == id);
    }

    public Employee? AddEmployee(string employeeName, Company company)
    {
        if (_factory == null || company == null)
        {
            return null;
        }

        return _factory.CreateEmployee(employeeName, company);
    }

    public Employee? AddEmployee(string employeeName, int companyId)
    {
        if (_factory == null)
        {
            return null;
        }

        return _factory.CreateEmployee(employeeName, companyId);
    }

    public int AddEmployees(List<Employee> emplist, Company company)
    {
        if (emplist == null || company == null || _factory == null)
        {
            return 0;
        }

        int addedCount = 0;
        foreach (var employee in emplist)
        {
            if (employee != null && !string.IsNullOrWhiteSpace(employee.Name))
            {
                _factory.CreateEmployee(employee.Name, company);
                addedCount++;
            }
        }

        return addedCount;
    }

    public Employee? UpdateEmployee(Employee employee, Company company)
    {
        if (employee == null || company == null)
        {
            return null;
        }

        var existingEmployee = company.Employees.FirstOrDefault(e => e.Id == employee.Id);
        if (existingEmployee == null)
        {
            return null;
        }

        existingEmployee.Name = employee.Name;
        existingEmployee.CompanyId = employee.CompanyId;
        existingEmployee.Company = employee.Company;

        return existingEmployee;
    }

    public void RemoveEmployee(Employee employee, Company company)
    {
        if (employee == null || company == null)
        {
            return;
        }

        var existingEmployee = company.Employees.FirstOrDefault(e => e.Id == employee.Id);
        if (existingEmployee != null)
        {
            company.Employees.Remove(existingEmployee);
        }
    }

    public IEnumerable<Employee> GetEmployees(Company company)
    {
        if (company == null)
        {
            return Enumerable.Empty<Employee>();
        }

        return company.Employees;
    }

    public Employee? GetEmployee(int employeeId, int companyId)
    {
        var company = GetCompany(companyId);
        if (company == null)
        {
            return null;
        }

        return company.Employees.FirstOrDefault(e => e.Id == employeeId);
    }
}