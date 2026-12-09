using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class EmployeeTests
{
    [Fact]
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var company = new Company("Тест", 1);
        context.Companies.Add(company);

        var result = repo.AddEmployee("Ангелина", company);

        Assert.Null(result);
    }

    [Fact]
    public void AddEmployee_ByCompanyObject_AddsSuccessfully()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Компания А")!;

        var result = repo.AddEmployee("Ангелина", company)!;

        Assert.NotNull(result);
        Assert.Equal("Ангелина", result.Name);
        Assert.Single(company.Employees);
        Assert.Equal(1, result.Id);
    }

    [Fact]
    public void AddEmployee_ByCompanyId_AddsSuccessfully()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Компания Б")!;

        var result = repo.AddEmployee("Ангелина", company.Id)!;

        Assert.NotNull(result);
        Assert.Single(company.Employees);
    }

    [Fact]
    public void AddEmployees_AddsMultipleAndReturnsCount()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Компания В")!;

        var empList = new List<Employee>
        {
            new Employee("Ангелина", 0, company.Id),
            new Employee("Сотрудник 2", 0, company.Id)
        };

        int count = repo.AddEmployees(empList, company);

        Assert.Equal(2, count);
        Assert.Equal(2, company.Employees.Count);
    }

    [Fact]
    public void GetEmployees_ReturnsAllForCompany()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Компания Г")!;
        repo.AddEmployee("Ангелина", company);
        repo.AddEmployee("Сотрудник 2", company);

        var result = repo.GetEmployees(company);

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public void GetEmployee_ById_ReturnsCorrectEmployee()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Компания Д")!;
        var emp = repo.AddEmployee("Ангелина", company)!;

        var result = repo.GetEmployee(emp.Id, company.Id);

        Assert.NotNull(result);
        Assert.Equal("Ангелина", result.Name);
    }

    [Fact]
    public void GetEmployee_WithIncorrectIds_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Компания Е")!;

        var result = repo.GetEmployee(999, 999);

        Assert.Null(result);
    }

    [Fact]
    public void UpdateEmployee_UpdatesNameSuccessfully()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Компания Ж")!;
        var emp = repo.AddEmployee("Ангелина", company)!;

        var updatedData = new Employee("Новое имя", emp.Id, company);

        var result = repo.UpdateEmployee(updatedData, company);

        Assert.NotNull(result);
        Assert.Equal("Новое имя", result.Name);
    }

    [Fact]
    public void RemoveEmployee_RemovesFromCompany()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Компания З")!;
        var emp = repo.AddEmployee("Ангелина", company)!;

        repo.RemoveEmployee(emp, company);

        Assert.Empty(company.Employees);
    }
}