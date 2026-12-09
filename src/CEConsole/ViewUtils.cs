using libCompEmp;

namespace CEConsole;

public static class ViewUtils
{
    public static void PrintCompanies(IEnumerable<Company> companies)
    {
        Console.WriteLine("\nСписок компаний:");
        bool any = false;
        foreach (var company in companies)
        {
            any = true;
            Console.WriteLine($"ID: {company.Id}, Название: {company.Name}, Сотрудников: {company.Employees.Count}");
        }
        if (!any)
        {
            Console.WriteLine("Пока нет ни одной компании.");
        }
        Console.WriteLine();
    }

    public static void PrintEmployees(Company company)
    {
        Console.WriteLine($"\nСотрудники компании \"{company.Name}\" (ID {company.Id}):");
        if (company.Employees.Count == 0)
        {
            Console.WriteLine("В этой компании пока нет сотрудников.");
        }
        else
        {
            foreach (var emp in company.Employees)
            {
                Console.WriteLine($"ID: {emp.Id}, Имя: {emp.Name}");
            }
        }
        Console.WriteLine();
    }

    public static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Ошибка: {message}");
        Console.ResetColor();
    }

    public static void PrintSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Успешно: {message}");
        Console.ResetColor();
    }
}