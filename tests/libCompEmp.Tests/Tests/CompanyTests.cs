using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class CompanyTests
{
    [Fact]
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);

        var result = repo.AddCompany("ООО Ромашка");

        Assert.Null(result);
        Assert.Empty(context.Companies);
    }

    [Fact]
    public void AddCompany_WithFactory_ReturnsCompanyAndAddsToContext()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var result = repo.AddCompany("ООО Вектор");

        Assert.NotNull(result);
        Assert.Equal("ООО Вектор", result.Name);
        Assert.Single(context.Companies);
        Assert.Equal(1, result.Id);
    }

    [Fact]
    public void AddCompanies_AddsMultipleCompaniesAndReturnsCount()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var companyList = new List<Company>
        {
            new Company("Компания 1", 0),
            new Company("Компания 2", 0)
        };

        int count = repo.AddCompanies(companyList);

        Assert.Equal(2, count);
        Assert.Equal(2, context.Companies.Count);
    }

    [Fact]
    public void GetCompanies_ReturnsAllCompanies()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Компания А");
        repo.AddCompany("Компания Б");

        var result = repo.GetCompanies();

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public void GetCompany_ById_ReturnsCorrectCompany()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var added = repo.AddCompany("Тестовая компания")!;

        var result = repo.GetCompany(added.Id);

        Assert.NotNull(result);
        Assert.Equal(added.Id, result.Id);
        Assert.Equal("Тестовая компания", result.Name);
    }

    [Fact]
    public void GetCompany_ByIncorrectId_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Компания");

        var result = repo.GetCompany(999);

        Assert.Null(result);
    }

    [Fact]
    public void UpdateCompany_UpdatesNameSuccessfully()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var original = repo.AddCompany("Старое название")!;

        var updatedData = new Company("Новое название", original.Id);

        var result = repo.UpdateCompany(updatedData);

        Assert.NotNull(result);
        Assert.Equal("Новое название", result.Name);
        Assert.Equal("Новое название", context.Companies.First().Name);
    }

    [Fact]
    public void RemoveCompany_RemovesCompanyFromContext()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Для удаления")!;

        repo.RemoveCompany(company);

        Assert.Empty(context.Companies);
    }
}