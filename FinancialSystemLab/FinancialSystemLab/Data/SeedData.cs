using FinancialSystemLab.Models;
using FinancialSystemLab.Repositories;

namespace FinancialSystemLab.Data;

public static class SeedData
{
    public static void Seed(
        IRepository<User> userRepo,
        IRepository<Bank> bankRepo,
        IRepository<Enterprise> enterpriseRepo,
        IRepository<Account> accountRepo,
        IRepository<Deposit> depositRepo,
        IRepository<SalaryRequest> salaryRequestRepo)
    {
        // Банки
        var bank1 = new Bank { Id = 1, Name = "Сбербанк" };
        var bank2 = new Bank { Id = 2, Name = "Тинькофф" };
        bankRepo.Add(bank1);
        bankRepo.Add(bank2);

        // Предприятия
        var ent1 = new Enterprise { Id = 1, Name = "ООО Ромашка" };
        var ent2 = new Enterprise { Id = 2, Name = "АО ТехноПром" };
        enterpriseRepo.Add(ent1);
        enterpriseRepo.Add(ent2);

        // Пользователи
        var client1 = new Client
        {
            Id = 1,
            FullName = "Иван Петров",
            Login = "ivan",
            Password = "123",
            IsApprovedByManager = false
        };
        var client2 = new Client
        {
            Id = 2,
            FullName = "Мария Смирнова",
            Login = "maria",
            Password = "123",
            IsApprovedByManager = true
        };
        var manager = new Manager
        {
            Id = 3,
            FullName = "Анна Менеджер",
            Login = "manager",
            Password = "123"
        };
        var admin = new Admin
        {
            Id = 4,
            FullName = "Админ Админов",
            Login = "admin",
            Password = "123"
        };

        userRepo.Add(client1);
        userRepo.Add(client2);
        userRepo.Add(manager);
        userRepo.Add(admin);

        // Для client2 создадим счёт и вклад для демонстрации
        var account = new Account
        {
            Id = 1,
            Owner = client2,
            Bank = bank1,
            Balance = 10000,
            AccountNumber = "ACC12345"
        };
        accountRepo.Add(account);
        client2.Accounts.Add(account);
        bank1.Accounts.Add(account);

        var deposit = new Deposit
        {
            Id = 1,
            Owner = client2,
            Bank = bank2,
            Balance = 5000,
            DepositNumber = "DEP12345"
        };
        depositRepo.Add(deposit);
        client2.Deposits.Add(deposit);
        bank2.Accounts.Add(account); // банк хранит счета, но вклады можно тоже добавить отдельно, если нужно

        // Заявка на зарплату для client2
        var salaryReq = new SalaryRequest
        {
            Id = 1,
            Client = client2,
            Enterprise = ent1,
            IsApproved = false,
            SalaryAmount = 60000
        };
        salaryRequestRepo.Add(salaryReq);
        client2.SalaryRequests.Add(salaryReq);
        ent1.SalaryRequests.Add(salaryReq);
    }
}