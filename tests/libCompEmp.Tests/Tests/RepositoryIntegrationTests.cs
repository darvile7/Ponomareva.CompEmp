using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void FullCycle_CreateCompanyAndEmployees_WorksCorrectly()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("Интеграция")!;
        var emp1 = repo.AddEmployee("Работник 1", company)!;
        var emp2 = repo.AddEmployee("Работник 2", company.Id)!;

        Assert.Single(context.Companies);
        Assert.Equal(2, company.Employees.Count);
        Assert.NotNull(emp1);
        Assert.NotNull(emp2);
    }

    [Fact]
    public void RemoveCompany_DeletesCompanyFromContext()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("Временная");
        repo.AddEmployee("Сотрудник", company);

        repo.RemoveCompany(company);

        Assert.Empty(context.Companies);
        Assert.Null(repo.GetCompany(company.Id));
    }
}