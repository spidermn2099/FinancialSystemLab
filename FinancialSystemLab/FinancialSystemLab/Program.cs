using FinancialSystemLab.Data;
using FinancialSystemLab.Models;
using FinancialSystemLab.Repositories;
using FinancialSystemLab.Services;
using FinancialSystemLab.Utils;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FinancialSystemLab;

class Program
{
    // Репозитории (in-memory)
    private static readonly IRepository<User> _userRepo = new UserRepository();
    private static readonly IRepository<Bank> _bankRepo = new BankRepository();
    private static readonly IRepository<Account> _accountRepo = new AccountRepository();
    private static readonly IRepository<Deposit> _depositRepo = new DepositRepository();
    private static readonly IRepository<Enterprise> _enterpriseRepo = new EnterpriseRepository();
    private static readonly IRepository<SalaryRequest> _salaryRequestRepo = new SalaryRequestRepository();
    private static readonly IRepository<Transaction> _transactionRepo = new TransactionRepository();
    private static readonly IRepository<Log> _logRepo = new LogRepository();

    // Сервисы
    private static IAuthService _authService = null!;
    private static IClientService _clientService = null!;
    private static IManagerService _managerService = null!;
    private static IAdminService _adminService = null!;

    // Текущий пользователь
    private static User? _currentUser;

    static void Main(string[] args)
    {
        // Инициализация сервисов с внедрением зависимостей
        _authService = new AuthService(_userRepo, _logRepo);
        _clientService = new ClientService(_accountRepo, _depositRepo, _transactionRepo, _logRepo, _salaryRequestRepo);
        _managerService = new ManagerService(_userRepo, _enterpriseRepo, _salaryRequestRepo, _accountRepo, _depositRepo, _logRepo);
        _adminService = new AdminService(_logRepo);

        // Наполнение тестовыми данными
        SeedData.Seed(_userRepo, _bankRepo, _enterpriseRepo, _accountRepo, _depositRepo, _salaryRequestRepo);

        // Главный цикл приложения
        while (true)
        {
            try
            {
                if (_currentUser == null)
                    ShowLoginMenu();
                else
                    ShowRoleMenu();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка: {ex.Message}");
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }
    }

    // ------------------------------------------------------------
    // МЕНЮ ВХОДА И РЕГИСТРАЦИИ
    // ------------------------------------------------------------

    static void ShowLoginMenu()
    {
        Console.Clear();
        Console.WriteLine("=== Добро пожаловать в Финансовую систему ===");
        Console.WriteLine("1. Войти");
        Console.WriteLine("2. Зарегистрироваться как клиент");
        Console.WriteLine("3. Выход");
        Console.Write("Выберите пункт: ");
        string? choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                Login();
                break;
            case "2":
                RegisterClient();
                break;
            case "3":
                Environment.Exit(0);
                break;
            default:
                Console.WriteLine("Неверный выбор. Нажмите любую клавишу...");
                Console.ReadKey();
                break;
        }
    }

    static void Login()
    {
        Console.Write("Логин: ");
        string login = Validator.ValidateNotEmpty(Console.ReadLine(), "Логин");
        Console.Write("Пароль: ");
        string password = Validator.ValidateNotEmpty(Console.ReadLine(), "Пароль");

        _currentUser = _authService.Authenticate(login, password);
        if (_currentUser == null)
            throw new Exception("Неверный логин или пароль");

        Console.WriteLine($"Добро пожаловать, {_currentUser.FullName}!");
        Console.ReadKey();
    }

    static void RegisterClient()
    {
        Console.Write("Полное имя: ");
        string fullName = Validator.ValidateNotEmpty(Console.ReadLine(), "Имя");
        Console.Write("Логин: ");
        string login = Validator.ValidateNotEmpty(Console.ReadLine(), "Логин");
        Console.Write("Пароль: ");
        string password = Validator.ValidateNotEmpty(Console.ReadLine(), "Пароль");

        var client = new Client
        {
            FullName = fullName,
            Login = login,
            Password = password,
            IsApprovedByManager = false
        };

        _authService.RegisterClient(client);
        Console.WriteLine("Регистрация прошла успешно. Ожидайте подтверждения менеджера.");
        Console.ReadKey();
    }

    // ------------------------------------------------------------
    // РАСПРЕДЕЛЕНИЕ ПО РОЛЯМ
    // ------------------------------------------------------------

    static void ShowRoleMenu()
    {
        switch (_currentUser)
        {
            case Client client:
                ShowClientMenu(client);
                break;
            case Manager manager:
                ShowManagerMenu(manager);
                break;
            case Admin admin:
                ShowAdminMenu(admin);
                break;
            default:
                throw new Exception("Неизвестная роль пользователя.");
        }
    }

    // ------------------------------------------------------------
    // МЕНЮ КЛИЕНТА
    // ------------------------------------------------------------

    static void ShowClientMenu(Client client)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"=== Меню клиента ({client.FullName}) ===");
            Console.WriteLine("1. Просмотр всех банков");
            Console.WriteLine("2. Мои счета");
            Console.WriteLine("3. Мои вклады");
            Console.WriteLine("4. Открыть счёт");
            Console.WriteLine("5. Закрыть счёт");
            Console.WriteLine("6. Перевод со счёта");
            Console.WriteLine("7. Перевод с вклада");
            Console.WriteLine("8. История операций");
            Console.WriteLine("9. Создать вклад");
            Console.WriteLine("10. Закрыть вклад");
            Console.WriteLine("11. Начислить проценты (накопление)");
            Console.WriteLine("12. Просмотр доступных предприятий");
            Console.WriteLine("13. Подать заявку на зарплатный проект");
            Console.WriteLine("14. Получить зарплату");
            Console.WriteLine("0. Выйти из аккаунта");
            Console.Write("Выберите пункт: ");
            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1": ViewBanks(); break;
                    case "2": ViewAccounts(client); break;
                    case "3": ViewDeposits(client); break;
                    case "4": OpenAccount(client); break;
                    case "5": CloseAccount(client); break;
                    case "6": TransferFromAccount(client); break;
                    case "7": TransferFromDeposit(client); break;
                    case "8": ViewHistory(client); break;
                    case "9": CreateDeposit(client); break;
                    case "10": CloseDeposit(client); break;
                    case "11": AccrueInterest(client); break;
                    case "12": ViewEnterprises(); break;
                    case "13": ApplyForSalary(client); break;
                    case "14": ReceiveSalary(client); break;
                    case "0":
                        _currentUser = null;
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Нажмите любую клавишу...");
                        Console.ReadKey();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка: {ex.Message}");
                Console.WriteLine("Нажмите любую клавишу...");
                Console.ReadKey();
            }
        }
    }

    // ------------------------------------------------------------
    // МЕТОДЫ ДЛЯ КЛИЕНТА
    // ------------------------------------------------------------

    static void ViewBanks()
    {
        var banks = _bankRepo.GetAll().ToList();
        Console.WriteLine("\nСписок банков:");
        foreach (var bank in banks)
            Console.WriteLine($"{bank.Id}. {bank.Name}");
        Console.ReadKey();
    }

    static void ViewAccounts(Client client)
    {
        if (!client.Accounts.Any())
        {
            Console.WriteLine("У вас нет счетов.");
        }
        else
        {
            Console.WriteLine("\nВаши счета:");
            foreach (var acc in client.Accounts)
                Console.WriteLine($"{acc.AccountNumber} – {acc.Balance} руб. {(acc.IsBlocked ? "(заблокирован)" : "")}");
        }
        Console.ReadKey();
    }

    static void ViewDeposits(Client client)
    {
        if (!client.Deposits.Any())
        {
            Console.WriteLine("У вас нет вкладов.");
        }
        else
        {
            Console.WriteLine("\nВаши вклады:");
            foreach (var dep in client.Deposits)
                Console.WriteLine($"{dep.DepositNumber} – {dep.Balance} руб., ставка {dep.InterestRate}% {(dep.IsBlocked ? "(заблокирован)" : "")}");
        }
        Console.ReadKey();
    }

    static void OpenAccount(Client client)
    {
        var banks = _bankRepo.GetAll().ToList();
        if (!banks.Any())
            throw new Exception("Нет доступных банков.");

        Console.WriteLine("\nВыберите банк для открытия счёта:");
        for (int i = 0; i < banks.Count; i++)
            Console.WriteLine($"{i + 1}. {banks[i].Name}");
        Console.Write("Введите номер банка: ");
        int index = Validator.ValidateIndex(Console.ReadLine(), banks.Count);
        var bank = banks[index - 1];

        _clientService.OpenAccount(client, bank);
        Console.WriteLine("Счёт успешно открыт!");
        Console.ReadKey();
    }

    static void CloseAccount(Client client)
    {
        var accounts = client.Accounts.Where(a => !a.IsBlocked).ToList();
        if (!accounts.Any())
            throw new Exception("Нет доступных для закрытия счетов.");

        Console.WriteLine("\nВыберите счёт для закрытия:");
        for (int i = 0; i < accounts.Count; i++)
            Console.WriteLine($"{i + 1}. {accounts[i].AccountNumber} – {accounts[i].Balance} руб.");
        Console.Write("Введите номер: ");
        int index = Validator.ValidateIndex(Console.ReadLine(), accounts.Count);
        var account = accounts[index - 1];

        _clientService.CloseAccount(client, account);
        Console.WriteLine("Счёт закрыт.");
        Console.ReadKey();
    }

    static void TransferFromAccount(Client client)
    {
        var accounts = client.Accounts.Where(a => !a.IsBlocked).ToList();
        if (!accounts.Any())
            throw new Exception("Нет доступных счетов для списания.");

        Console.WriteLine("\nВыберите счёт для списания:");
        for (int i = 0; i < accounts.Count; i++)
            Console.WriteLine($"{i + 1}. {accounts[i].AccountNumber} – {accounts[i].Balance} руб.");
        Console.Write("Введите номер: ");
        int srcIndex = Validator.ValidateIndex(Console.ReadLine(), accounts.Count);
        var source = accounts[srcIndex - 1];

        Console.Write("Введите сумму перевода: ");
        decimal amount = Validator.ValidatePositiveDecimal(Console.ReadLine(), "Сумма");

        Console.WriteLine("Куда перевести?");
        Console.WriteLine("1. На счёт");
        Console.WriteLine("2. На вклад");
        Console.Write("Выберите: ");
        string destType = Console.ReadLine() ?? "";

        if (destType == "1")
        {
            var allAccounts = _accountRepo.GetAll().Where(a => !a.IsBlocked).ToList();
            if (!allAccounts.Any())
                throw new Exception("Нет доступных счетов для зачисления.");
            Console.WriteLine("\nВыберите счёт получателя:");
            for (int i = 0; i < allAccounts.Count; i++)
                Console.WriteLine($"{i + 1}. {allAccounts[i].AccountNumber} (владелец {allAccounts[i].Owner.FullName}) – {allAccounts[i].Balance} руб.");
            Console.Write("Введите номер: ");
            int destIndex = Validator.ValidateIndex(Console.ReadLine(), allAccounts.Count);
            var destination = allAccounts[destIndex - 1];

            _clientService.TransferFromAccount(client, source, amount, destination);
            Console.WriteLine("Перевод выполнен.");
        }
        else if (destType == "2")
        {
            var allDeposits = _depositRepo.GetAll().Where(d => !d.IsBlocked).ToList();
            if (!allDeposits.Any())
                throw new Exception("Нет доступных вкладов для зачисления.");
            Console.WriteLine("\nВыберите вклад получателя:");
            for (int i = 0; i < allDeposits.Count; i++)
                Console.WriteLine($"{i + 1}. {allDeposits[i].DepositNumber} (владелец {allDeposits[i].Owner.FullName}) – {allDeposits[i].Balance} руб.");
            Console.Write("Введите номер: ");
            int destIndex = Validator.ValidateIndex(Console.ReadLine(), allDeposits.Count);
            var destination = allDeposits[destIndex - 1];

            _clientService.TransferFromAccount(client, source, amount, destination);
            Console.WriteLine("Перевод выполнен.");
        }
        else
        {
            throw new Exception("Неверный тип назначения.");
        }
        Console.ReadKey();
    }

    static void TransferFromDeposit(Client client)
    {
        var deposits = client.Deposits.Where(d => !d.IsBlocked).ToList();
        if (!deposits.Any())
            throw new Exception("Нет доступных вкладов для списания.");

        Console.WriteLine("\nВыберите вклад для списания:");
        for (int i = 0; i < deposits.Count; i++)
            Console.WriteLine($"{i + 1}. {deposits[i].DepositNumber} – {deposits[i].Balance} руб.");
        Console.Write("Введите номер: ");
        int srcIndex = Validator.ValidateIndex(Console.ReadLine(), deposits.Count);
        var source = deposits[srcIndex - 1];

        Console.Write("Введите сумму перевода: ");
        decimal amount = Validator.ValidatePositiveDecimal(Console.ReadLine(), "Сумма");

        Console.WriteLine("Куда перевести?");
        Console.WriteLine("1. На счёт");
        Console.WriteLine("2. На вклад");
        Console.Write("Выберите: ");
        string destType = Console.ReadLine() ?? "";

        if (destType == "1")
        {
            var allAccounts = _accountRepo.GetAll().Where(a => !a.IsBlocked).ToList();
            if (!allAccounts.Any())
                throw new Exception("Нет доступных счетов для зачисления.");
            Console.WriteLine("\nВыберите счёт получателя:");
            for (int i = 0; i < allAccounts.Count; i++)
                Console.WriteLine($"{i + 1}. {allAccounts[i].AccountNumber} (владелец {allAccounts[i].Owner.FullName}) – {allAccounts[i].Balance} руб.");
            Console.Write("Введите номер: ");
            int destIndex = Validator.ValidateIndex(Console.ReadLine(), allAccounts.Count);
            var destination = allAccounts[destIndex - 1];

            _clientService.TransferFromDeposit(client, source, amount, destination);
            Console.WriteLine("Перевод выполнен.");
        }
        else if (destType == "2")
        {
            var allDeposits = _depositRepo.GetAll().Where(d => !d.IsBlocked).ToList();
            if (!allDeposits.Any())
                throw new Exception("Нет доступных вкладов для зачисления.");
            Console.WriteLine("\nВыберите вклад получателя:");
            for (int i = 0; i < allDeposits.Count; i++)
                Console.WriteLine($"{i + 1}. {allDeposits[i].DepositNumber} (владелец {allDeposits[i].Owner.FullName}) – {allDeposits[i].Balance} руб.");
            Console.Write("Введите номер: ");
            int destIndex = Validator.ValidateIndex(Console.ReadLine(), allDeposits.Count);
            var destination = allDeposits[destIndex - 1];

            _clientService.TransferFromDeposit(client, source, amount, destination);
            Console.WriteLine("Перевод выполнен.");
        }
        else
        {
            throw new Exception("Неверный тип назначения.");
        }
        Console.ReadKey();
    }

    static void ViewHistory(Client client)
    {
        var history = _clientService.GetTransactionHistory(client).ToList();
        if (!history.Any())
        {
            Console.WriteLine("История операций пуста.");
        }
        else
        {
            Console.WriteLine("\nИстория операций:");
            foreach (var t in history.OrderByDescending(t => t.Date))
            {
                Console.WriteLine($"{t.Date:dd.MM.yyyy HH:mm} – {t.Description} – {t.Amount} руб. ({t.Type})");
            }
        }
        Console.ReadKey();
    }

    static void CreateDeposit(Client client)
    {
        var banks = _bankRepo.GetAll().ToList();
        if (!banks.Any())
            throw new Exception("Нет доступных банков.");

        Console.WriteLine("\nВыберите банк для открытия вклада:");
        for (int i = 0; i < banks.Count; i++)
            Console.WriteLine($"{i + 1}. {banks[i].Name}");
        Console.Write("Введите номер банка: ");
        int bankIndex = Validator.ValidateIndex(Console.ReadLine(), banks.Count);
        var bank = banks[bankIndex - 1];

        Console.Write("Введите начальную сумму вклада: ");
        decimal amount = Validator.ValidatePositiveDecimal(Console.ReadLine(), "Сумма");

        _clientService.CreateDeposit(client, bank, amount);
        Console.WriteLine("Вклад успешно создан!");
        Console.ReadKey();
    }

    static void CloseDeposit(Client client)
    {
        var deposits = client.Deposits.Where(d => !d.IsBlocked).ToList();
        if (!deposits.Any())
            throw new Exception("Нет доступных для закрытия вкладов.");

        Console.WriteLine("\nВыберите вклад для закрытия:");
        for (int i = 0; i < deposits.Count; i++)
            Console.WriteLine($"{i + 1}. {deposits[i].DepositNumber} – {deposits[i].Balance} руб.");
        Console.Write("Введите номер: ");
        int index = Validator.ValidateIndex(Console.ReadLine(), deposits.Count);
        var deposit = deposits[index - 1];

        _clientService.CloseDeposit(client, deposit);
        Console.WriteLine("Вклад закрыт.");
        Console.ReadKey();
    }

    static void AccrueInterest(Client client)
    {
        var deposits = client.Deposits.Where(d => !d.IsBlocked).ToList();
        if (!deposits.Any())
            throw new Exception("Нет вкладов для начисления процентов.");

        Console.WriteLine("\nВыберите вклад для начисления процентов:");
        for (int i = 0; i < deposits.Count; i++)
            Console.WriteLine($"{i + 1}. {deposits[i].DepositNumber} – {deposits[i].Balance} руб., ставка {deposits[i].InterestRate}%");
        Console.Write("Введите номер: ");
        int index = Validator.ValidateIndex(Console.ReadLine(), deposits.Count);
        var deposit = deposits[index - 1];

        _clientService.AccrueInterest(deposit);
        Console.WriteLine($"Проценты начислены. Новый баланс: {deposit.Balance} руб.");
        Console.ReadKey();
    }

    static void ViewEnterprises()
    {
        var enterprises = _enterpriseRepo.GetAll().ToList();
        if (!enterprises.Any())
        {
            Console.WriteLine("Нет доступных предприятий.");
        }
        else
        {
            Console.WriteLine("\nСписок предприятий:");
            foreach (var ent in enterprises)
                Console.WriteLine($"{ent.Id}. {ent.Name}");
        }
        Console.ReadKey();
    }

    static void ApplyForSalary(Client client)
    {
        var enterprises = _enterpriseRepo.GetAll().ToList();
        if (!enterprises.Any())
            throw new Exception("Нет доступных предприятий.");

        Console.WriteLine("\nВыберите предприятие для подачи заявки:");
        for (int i = 0; i < enterprises.Count; i++)
            Console.WriteLine($"{i + 1}. {enterprises[i].Name}");
        Console.Write("Введите номер: ");
        int index = Validator.ValidateIndex(Console.ReadLine(), enterprises.Count);
        var enterprise = enterprises[index - 1];

        _clientService.ApplyForSalary(client, enterprise);
        Console.WriteLine("Заявка на зарплатный проект подана. Ожидайте подтверждения менеджера.");
        Console.ReadKey();
    }

    static void ReceiveSalary(Client client)
    {
        var approvedRequests = client.SalaryRequests.Where(r => r.IsApproved).ToList();
        if (!approvedRequests.Any())
            throw new Exception("Нет одобренных заявок на зарплату.");

        SalaryRequest request;
        if (approvedRequests.Count == 1)
        {
            request = approvedRequests.First();
            Console.WriteLine($"Найдена одобренная заявка от предприятия {request.Enterprise.Name} на сумму {request.SalaryAmount} руб.");
        }
        else
        {
            Console.WriteLine("\nВыберите заявку:");
            for (int i = 0; i < approvedRequests.Count; i++)
                Console.WriteLine($"{i + 1}. {approvedRequests[i].Enterprise.Name} – {approvedRequests[i].SalaryAmount} руб.");
            Console.Write("Введите номер: ");
            int idx = Validator.ValidateIndex(Console.ReadLine(), approvedRequests.Count);
            request = approvedRequests[idx - 1];
        }

        var accounts = client.Accounts.Where(a => !a.IsBlocked).ToList();
        if (!accounts.Any())
            throw new Exception("У вас нет доступных счетов для зачисления.");

        Console.WriteLine("\nВыберите счёт для зачисления:");
        for (int i = 0; i < accounts.Count; i++)
            Console.WriteLine($"{i + 1}. {accounts[i].AccountNumber} – {accounts[i].Balance} руб.");
        Console.Write("Введите номер: ");
        int accIndex = Validator.ValidateIndex(Console.ReadLine(), accounts.Count);
        var targetAccount = accounts[accIndex - 1];

        _clientService.ReceiveSalary(client, targetAccount, request);
        Console.WriteLine($"Зарплата {request.SalaryAmount} руб. зачислена на счёт {targetAccount.AccountNumber}.");
        Console.ReadKey();
    }

    // ------------------------------------------------------------
    // МЕНЮ МЕНЕДЖЕРА
    // ------------------------------------------------------------

    static void ShowManagerMenu(Manager manager)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"=== Меню менеджера ({manager.FullName}) ===");
            Console.WriteLine("1. Подтвердить регистрацию клиента");
            Console.WriteLine("2. Просмотр всех предприятий с сотрудниками");
            Console.WriteLine("3. Добавить клиента в предприятие");
            Console.WriteLine("4. Удалить клиента из предприятия");
            Console.WriteLine("5. Подтвердить заявку на зарплату");
            Console.WriteLine("6. Заблокировать/разблокировать счёт");
            Console.WriteLine("7. Заблокировать/разблокировать вклад");
            Console.WriteLine("8. Просмотр истории счёта");
            Console.WriteLine("0. Выйти");
            Console.Write("Выберите пункт: ");
            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1": ApproveClientRegistration(); break;
                    case "2": ViewEnterprisesWithEmployees(); break;
                    case "3": AddEmployeeToEnterprise(); break;
                    case "4": RemoveEmployeeFromEnterprise(); break;
                    case "5": ApproveSalaryRequest(); break;
                    case "6": ToggleAccountBlock(); break;
                    case "7": ToggleDepositBlock(); break;
                    case "8": ViewAccountHistory(); break;
                    case "0":
                        _currentUser = null;
                        return;
                    default:
                        Console.WriteLine("Неверный выбор.");
                        Console.ReadKey();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка: {ex.Message}");
                Console.ReadKey();
            }
        }
    }

    // ------------------------------------------------------------
    // МЕТОДЫ ДЛЯ МЕНЕДЖЕРА
    // ------------------------------------------------------------

    static void ApproveClientRegistration()
    {
        var unapproved = _userRepo.GetAll().OfType<Client>().Where(c => !c.IsApprovedByManager).ToList();
        if (!unapproved.Any())
        {
            Console.WriteLine("Нет клиентов, ожидающих подтверждения.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine("\nКлиенты, ожидающие подтверждения:");
        for (int i = 0; i < unapproved.Count; i++)
            Console.WriteLine($"{i + 1}. {unapproved[i].FullName} (логин: {unapproved[i].Login})");
        Console.Write("Выберите номер клиента: ");
        int index = Validator.ValidateIndex(Console.ReadLine(), unapproved.Count);
        var client = unapproved[index - 1];

        _managerService.ApproveClientRegistration(client.Id);
        Console.WriteLine($"Клиент {client.FullName} подтверждён.");
        Console.ReadKey();
    }

    static void ViewEnterprisesWithEmployees()
    {
        var enterprises = _enterpriseRepo.GetAll().ToList();
        if (!enterprises.Any())
        {
            Console.WriteLine("Нет предприятий.");
        }
        else
        {
            foreach (var ent in enterprises)
            {
                Console.WriteLine($"\nПредприятие: {ent.Name}");
                if (ent.Employees.Any())
                {
                    Console.WriteLine("Сотрудники:");
                    foreach (var emp in ent.Employees)
                        Console.WriteLine($"  - {emp.FullName} (логин: {emp.Login})");
                }
                else
                {
                    Console.WriteLine("  Нет сотрудников.");
                }
            }
        }
        Console.ReadKey();
    }

    static void AddEmployeeToEnterprise()
    {
        var enterprises = _enterpriseRepo.GetAll().ToList();
        if (!enterprises.Any())
            throw new Exception("Нет предприятий.");

        Console.WriteLine("\nВыберите предприятие:");
        for (int i = 0; i < enterprises.Count; i++)
            Console.WriteLine($"{i + 1}. {enterprises[i].Name}");
        Console.Write("Введите номер: ");
        int entIndex = Validator.ValidateIndex(Console.ReadLine(), enterprises.Count);
        var enterprise = enterprises[entIndex - 1];

        var clients = _userRepo.GetAll().OfType<Client>().Where(c => c.IsApprovedByManager && c.Enterprise == null).ToList();
        if (!clients.Any())
            throw new Exception("Нет доступных клиентов для добавления.");

        Console.WriteLine("\nВыберите клиента:");
        for (int i = 0; i < clients.Count; i++)
            Console.WriteLine($"{i + 1}. {clients[i].FullName} (логин: {clients[i].Login})");
        Console.Write("Введите номер: ");
        int clientIndex = Validator.ValidateIndex(Console.ReadLine(), clients.Count);
        var client = clients[clientIndex - 1];

        _managerService.AddEmployeeToEnterprise(enterprise.Id, client.Id);
        Console.WriteLine($"Клиент {client.FullName} добавлен в предприятие {enterprise.Name}.");
        Console.ReadKey();
    }

    static void RemoveEmployeeFromEnterprise()
    {
        var enterprises = _enterpriseRepo.GetAll().Where(e => e.Employees.Any()).ToList();
        if (!enterprises.Any())
            throw new Exception("Нет предприятий с сотрудниками.");

        Console.WriteLine("\nВыберите предприятие:");
        for (int i = 0; i < enterprises.Count; i++)
            Console.WriteLine($"{i + 1}. {enterprises[i].Name}");
        Console.Write("Введите номер: ");
        int entIndex = Validator.ValidateIndex(Console.ReadLine(), enterprises.Count);
        var enterprise = enterprises[entIndex - 1];

        var employees = enterprise.Employees.ToList();
        Console.WriteLine("\nВыберите сотрудника для удаления:");
        for (int i = 0; i < employees.Count; i++)
            Console.WriteLine($"{i + 1}. {employees[i].FullName} (логин: {employees[i].Login})");
        Console.Write("Введите номер: ");
        int empIndex = Validator.ValidateIndex(Console.ReadLine(), employees.Count);
        var client = employees[empIndex - 1];

        _managerService.RemoveEmployeeFromEnterprise(enterprise.Id, client.Id);
        Console.WriteLine($"Клиент {client.FullName} удалён из предприятия {enterprise.Name}.");
        Console.ReadKey();
    }

    static void ApproveSalaryRequest()
    {
        var pendingRequests = _salaryRequestRepo.GetAll().Where(r => !r.IsApproved).ToList();
        if (!pendingRequests.Any())
        {
            Console.WriteLine("Нет заявок, ожидающих подтверждения.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine("\nЗаявки на зарплату, ожидающие подтверждения:");
        for (int i = 0; i < pendingRequests.Count; i++)
        {
            var req = pendingRequests[i];
            Console.WriteLine($"{i + 1}. Клиент: {req.Client.FullName}, Предприятие: {req.Enterprise.Name}, Сумма: {req.SalaryAmount} руб.");
        }
        Console.Write("Выберите номер заявки: ");
        int index = Validator.ValidateIndex(Console.ReadLine(), pendingRequests.Count);
        var request = pendingRequests[index - 1];

        _managerService.ApproveSalaryRequest(request.Id);
        Console.WriteLine("Заявка подтверждена.");
        Console.ReadKey();
    }

    static void ToggleAccountBlock()
    {
        var accounts = _accountRepo.GetAll().ToList();
        if (!accounts.Any())
            throw new Exception("Нет счетов.");

        Console.WriteLine("\nВыберите счёт:");
        for (int i = 0; i < accounts.Count; i++)
        {
            var acc = accounts[i];
            Console.WriteLine($"{i + 1}. {acc.AccountNumber} (владелец {acc.Owner.FullName}) – {acc.Balance} руб. {(acc.IsBlocked ? "[ЗАБЛОКИРОВАН]" : "[АКТИВЕН]")}");
        }
        Console.Write("Введите номер: ");
        int index = Validator.ValidateIndex(Console.ReadLine(), accounts.Count);
        var account = accounts[index - 1];

        _managerService.ToggleAccountBlock(account.Id);
        Console.WriteLine($"Статус блокировки счёта изменён. Теперь счёт {(account.IsBlocked ? "заблокирован" : "разблокирован")}.");
        Console.ReadKey();
    }

    static void ToggleDepositBlock()
    {
        var deposits = _depositRepo.GetAll().ToList();
        if (!deposits.Any())
            throw new Exception("Нет вкладов.");

        Console.WriteLine("\nВыберите вклад:");
        for (int i = 0; i < deposits.Count; i++)
        {
            var dep = deposits[i];
            Console.WriteLine($"{i + 1}. {dep.DepositNumber} (владелец {dep.Owner.FullName}) – {dep.Balance} руб. {(dep.IsBlocked ? "[ЗАБЛОКИРОВАН]" : "[АКТИВЕН]")}");
        }
        Console.Write("Введите номер: ");
        int index = Validator.ValidateIndex(Console.ReadLine(), deposits.Count);
        var deposit = deposits[index - 1];

        _managerService.ToggleDepositBlock(deposit.Id);
        Console.WriteLine($"Статус блокировки вклада изменён. Теперь вклад {(deposit.IsBlocked ? "заблокирован" : "разблокирован")}.");
        Console.ReadKey();
    }

    static void ViewAccountHistory()
    {
        var accounts = _accountRepo.GetAll().ToList();
        if (!accounts.Any())
            throw new Exception("Нет счетов.");

        Console.WriteLine("\nВыберите счёт для просмотра истории:");
        for (int i = 0; i < accounts.Count; i++)
        {
            var acc = accounts[i];
            Console.WriteLine($"{i + 1}. {acc.AccountNumber} (владелец {acc.Owner.FullName})");
        }
        Console.Write("Введите номер: ");
        int index = Validator.ValidateIndex(Console.ReadLine(), accounts.Count);
        var account = accounts[index - 1];

        var history = _managerService.GetAccountTransactionHistory(account.Id).ToList();
        if (!history.Any())
        {
            Console.WriteLine("История по счёту пуста.");
        }
        else
        {
            Console.WriteLine($"\nИстория операций по счёту {account.AccountNumber}:");
            foreach (var t in history.OrderByDescending(t => t.Date))
                Console.WriteLine($"{t.Date:dd.MM.yyyy HH:mm} – {t.Description} – {t.Amount} руб.");
        }
        Console.ReadKey();
    }

    // ------------------------------------------------------------
    // МЕНЮ АДМИНИСТРАТОРА
    // ------------------------------------------------------------

    static void ShowAdminMenu(Admin admin)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"=== Меню администратора ({admin.FullName}) ===");
            Console.WriteLine("1. Просмотр всех логов");
            Console.WriteLine("2. Отменить действие (по ID лога)");
            Console.WriteLine("0. Выйти");
            Console.Write("Выберите пункт: ");
            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1": ViewAllLogs(); break;
                    case "2": CancelLog(); break;
                    case "0":
                        _currentUser = null;
                        return;
                    default:
                        Console.WriteLine("Неверный выбор.");
                        Console.ReadKey();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка: {ex.Message}");
                Console.ReadKey();
            }
        }
    }

    // ------------------------------------------------------------
    // МЕТОДЫ ДЛЯ АДМИНИСТРАТОРА
    // ------------------------------------------------------------

    static void ViewAllLogs()
    {
        var logs = _adminService.GetAllLogs().ToList();
        if (!logs.Any())
        {
            Console.WriteLine("Логов нет.");
        }
        else
        {
            Console.WriteLine("\nВсе логи действий:");
            foreach (var log in logs.OrderByDescending(l => l.Timestamp))
            {
                Console.WriteLine($"[{log.Timestamp:dd.MM.yyyy HH:mm}] {log.Role} {log.UserLogin}: {log.Action} {(log.IsCanceled ? "[ОТМЕНЕНО]" : "")}");
            }
        }
        Console.ReadKey();
    }

    static void CancelLog()
    {
        Console.Write("Введите ID лога для отмены: ");
        if (!int.TryParse(Console.ReadLine(), out int logId) || logId <= 0)
            throw new Exception("Некорректный ID.");

        _adminService.CancelAction(logId);
        Console.WriteLine("Действие отмечено как отменённое (логика отката не реализована).");
        Console.ReadKey();
    }
}