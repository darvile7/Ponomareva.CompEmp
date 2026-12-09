using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly AppContextInitializer _initializer;
    private readonly Repository _repo;

    public Menu(AppContextInitializer initializer)
    {
        _initializer = initializer;
        _repo = initializer.Repository;
    }

    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Главное меню");
            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр всех данных");
            Console.WriteLine("4. Очистить все данные");
            Console.WriteLine("0. Выход");

            int choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1:
                    ManageCompaniesMenu();
                    break;
                case 2:
                    ManageEmployeesMenu();
                    break;
                case 3:
                    ViewData();
                    break;
                case 4:
                    ClearData();
                    break;
                case 0:
                    return;
                default:
                    ViewUtils.PrintError("Такого пункта нет в меню.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private void ManageCompaniesMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Управление компаниями");
            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Изменить название компании");
            Console.WriteLine("3. Удалить компанию");
            Console.WriteLine("4. Показать все компании");
            Console.WriteLine("0. Назад в главное меню");

            int choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1:
                    string name = ConsoleInput.ReadString("Введите название новой компании: ");
                    _repo.AddCompany(name);
                    ViewUtils.PrintSuccess("Компания добавлена.");
                    Console.ReadKey();
                    break;

                case 2:
                    ViewUtils.PrintCompanies(_repo.GetCompanies());
                    int id = ConsoleInput.ReadInt("Введите ID компании для изменения: ");
                    var comp = _repo.GetCompany(id);

                    if (comp == null)
                    {
                        ViewUtils.PrintError("Компания не найдена.");
                    }
                    else
                    {
                        string newName = ConsoleInput.ReadString("Введите новое название: ");
                        comp.Name = newName;
                        _repo.UpdateCompany(comp);
                        ViewUtils.PrintSuccess("Название обновлено.");
                    }
                    Console.ReadKey();
                    break;

                case 3:
                    ViewUtils.PrintCompanies(_repo.GetCompanies());
                    int delId = ConsoleInput.ReadInt("Введите ID компании для удаления: ");
                    var delComp = _repo.GetCompany(delId);

                    if (delComp != null)
                    {
                        _repo.RemoveCompany(delComp);
                        ViewUtils.PrintSuccess("Компания удалена.");
                    }
                    else
                    {
                        ViewUtils.PrintError("Компания не найдена.");
                    }
                    Console.ReadKey();
                    break;

                case 4:
                    ViewUtils.PrintCompanies(_repo.GetCompanies());
                    Console.ReadKey();
                    break;

                case 0:
                    return;

                default:
                    ViewUtils.PrintError("Такого пункта нет.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private void ManageEmployeesMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Управление сотрудниками");
            Console.WriteLine("1. Добавить сотрудника");
            Console.WriteLine("2. Изменить имя сотрудника");
            Console.WriteLine("3. Удалить сотрудника");
            Console.WriteLine("4. Показать сотрудников компании");
            Console.WriteLine("0. Назад в главное меню");

            int choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1:
                    ViewUtils.PrintCompanies(_repo.GetCompanies());
                    int companyId = ConsoleInput.ReadInt("Введите ID компании, куда добавить сотрудника: ");
                    var company = _repo.GetCompany(companyId);

                    if (company == null)
                    {
                        ViewUtils.PrintError("Компания не найдена.");
                        Console.ReadKey();
                        break;
                    }

                    string empName = ConsoleInput.ReadString("Введите имя сотрудника: ");
                    _repo.AddEmployee(empName, company);
                    ViewUtils.PrintSuccess("Сотрудник добавлен.");
                    Console.ReadKey();
                    break;

                case 2:
                    int cId = ConsoleInput.ReadInt("Введите ID компании сотрудника: ");
                    var c = _repo.GetCompany(cId);

                    if (c == null)
                    {
                        ViewUtils.PrintError("Компания не найдена.");
                        Console.ReadKey();
                        break;
                    }

                    ViewUtils.PrintEmployees(c);
                    int eId = ConsoleInput.ReadInt("Введите ID сотрудника для изменения: ");
                    var emp = _repo.GetEmployee(eId, c.Id);

                    if (emp == null)
                    {
                        ViewUtils.PrintError("Сотрудник не найден.");
                    }
                    else
                    {
                        string newName = ConsoleInput.ReadString("Введите новое имя: ");
                        emp.Name = newName;
                        _repo.UpdateEmployee(emp, c);
                        ViewUtils.PrintSuccess("Имя сотрудника обновлено.");
                    }
                    Console.ReadKey();
                    break;

                case 3:
                    int delCId = ConsoleInput.ReadInt("Введите ID компании: ");
                    var delC = _repo.GetCompany(delCId);

                    if (delC == null)
                    {
                        ViewUtils.PrintError("Компания не найдена.");
                        Console.ReadKey();
                        break;
                    }

                    ViewUtils.PrintEmployees(delC);
                    int delEId = ConsoleInput.ReadInt("Введите ID сотрудника для удаления: ");
                    var delEmp = _repo.GetEmployee(delEId, delC.Id);

                    if (delEmp != null)
                    {
                        _repo.RemoveEmployee(delEmp, delC);
                        ViewUtils.PrintSuccess("Сотрудник удален.");
                    }
                    else
                    {
                        ViewUtils.PrintError("Сотрудник не найден.");
                    }
                    Console.ReadKey();
                    break;

                case 4:
                    int viewCId = ConsoleInput.ReadInt("Введите ID компании: ");
                    var viewC = _repo.GetCompany(viewCId);

                    if (viewC != null)
                    {
                        ViewUtils.PrintEmployees(viewC);
                    }
                    else
                    {
                        ViewUtils.PrintError("Компания не найдена.");
                    }
                    Console.ReadKey();
                    break;

                case 0:
                    return;

                default:
                    ViewUtils.PrintError("Такого пункта нет.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private void ViewData()
    {
        Console.Clear();
        var companies = _repo.GetCompanies();
        bool hasData = false;

        foreach (var c in companies)
        {
            hasData = true;
            ViewUtils.PrintEmployees(c);
        }

        if (!hasData)
        {
            Console.WriteLine("База данных пуста.");
        }

        Console.WriteLine("Нажмите любую клавишу для возврата...");
        Console.ReadKey();
    }

    private void ClearData()
    {
        _initializer.Context.Companies.Clear();
        ViewUtils.PrintSuccess("Все данные успешно очищены.");
        Console.ReadKey();
    }
}