using System;
using System.Collections.Generic;
using System.Linq;
using FinancialSystemLab.Models;
using FinancialSystemLab.Repositories;

namespace FinancialSystemLab.Services;

public class ClientService : IClientService
{
    private readonly IRepository<Account> _accountRepo;
    private readonly IRepository<Deposit> _depositRepo;
    private readonly IRepository<Transaction> _transactionRepo;
    private readonly IRepository<Log> _logRepo;
    private readonly IRepository<SalaryRequest> _salaryRequestRepo;

    // Конструктор с внедрением всех зависимостей
    public ClientService(
        IRepository<Account> accountRepo,
        IRepository<Deposit> depositRepo,
        IRepository<Transaction> transactionRepo,
        IRepository<Log> logRepo,
        IRepository<SalaryRequest> salaryRequestRepo)
    {
        _accountRepo = accountRepo;
        _depositRepo = depositRepo;
        _transactionRepo = transactionRepo;
        _logRepo = logRepo;
        _salaryRequestRepo = salaryRequestRepo;
    }

    // 1. Открытие счёта
    public void OpenAccount(Client client, Bank bank)
    {
        if (!client.IsApprovedByManager)
            throw new Exception("Клиент не подтверждён менеджером.");

        var account = new Account
        {
            Owner = client,
            Bank = bank,
            Balance = 0
        };
        account.Id = _accountRepo.GetAll().Any() ? _accountRepo.GetAll().Max(a => a.Id) + 1 : 1;
        _accountRepo.Add(account);
        client.Accounts.Add(account);
        bank.Accounts.Add(account);

        _logRepo.Add(new Log
        {
            Action = $"Client {client.Login} opened account {account.AccountNumber}",
            UserLogin = client.Login,
            Role = "Client"
        });
    }

    // 2. Закрытие счёта
    public void CloseAccount(Client client, Account account)
    {
        if (account.Owner.Id != client.Id)
            throw new Exception("Это не ваш счёт.");
        if (account.IsBlocked)
            throw new Exception("Счёт заблокирован, закрытие невозможно.");
        if (account.Balance > 0)
            throw new Exception("Нельзя закрыть счёт с положительным балансом. Сначала переведите средства.");

        _accountRepo.Delete(account.Id);
        client.Accounts.Remove(account);
        account.Bank.Accounts.Remove(account);

        _logRepo.Add(new Log
        {
            Action = $"Client {client.Login} closed account {account.AccountNumber}",
            UserLogin = client.Login,
            Role = "Client"
        });
    }

    // 3. Перевод со счёта (на счёт или вклад)
    public void TransferFromAccount(Client client, Account source, decimal amount, object destination)
    {
        if (source.IsBlocked)
            throw new Exception("Исходный счёт заблокирован.");
        if (source.Owner.Id != client.Id)
            throw new Exception("Это не ваш счёт.");
        if (source.Balance < amount)
            throw new Exception("Недостаточно средств.");

        Transaction transaction = new Transaction
        {
            Amount = amount,
            Type = "TransferFromAccount"
        };

        if (destination is Account destAccount)
        {
            if (destAccount.IsBlocked)
                throw new Exception("Счёт назначения заблокирован.");
            source.Balance -= amount;
            destAccount.Balance += amount;
            transaction.Description = $"Перевод со счёта {source.AccountNumber} на счёт {destAccount.AccountNumber}";
            transaction.SourceAccount = source;
            transaction.DestinationAccount = destAccount;
            destAccount.Transactions.Add(transaction);
        }
        else if (destination is Deposit destDeposit)
        {
            if (destDeposit.IsBlocked)
                throw new Exception("Вклад назначения заблокирован.");
            source.Balance -= amount;
            destDeposit.Balance += amount;
            transaction.Description = $"Перевод со счёта {source.AccountNumber} на вклад {destDeposit.DepositNumber}";
            transaction.SourceAccount = source;
            transaction.DestinationDeposit = destDeposit;
            destDeposit.Transactions.Add(transaction);
        }
        else
        {
            throw new Exception("Неверный тип назначения. Должен быть счёт или вклад.");
        }

        transaction.Id = _transactionRepo.GetAll().Any() ? _transactionRepo.GetAll().Max(t => t.Id) + 1 : 1;
        source.Transactions.Add(transaction);
        _transactionRepo.Add(transaction);

        _logRepo.Add(new Log
        {
            Action = $"Client {client.Login} transferred {amount} from account {source.AccountNumber}",
            UserLogin = client.Login,
            Role = "Client"
        });
    }

    // 4. Перевод с вклада (на счёт или другой вклад)
    public void TransferFromDeposit(Client client, Deposit source, decimal amount, object destination)
    {
        if (source.IsBlocked)
            throw new Exception("Исходный вклад заблокирован.");
        if (source.Owner.Id != client.Id)
            throw new Exception("Это не ваш вклад.");
        if (source.Balance < amount)
            throw new Exception("Недостаточно средств на вкладе.");

        Transaction transaction = new Transaction
        {
            Amount = amount,
            Type = "TransferFromDeposit"
        };

        if (destination is Account destAccount)
        {
            if (destAccount.IsBlocked)
                throw new Exception("Счёт назначения заблокирован.");
            source.Balance -= amount;
            destAccount.Balance += amount;
            transaction.Description = $"Перевод с вклада {source.DepositNumber} на счёт {destAccount.AccountNumber}";
            transaction.SourceDeposit = source;
            transaction.DestinationAccount = destAccount;
            destAccount.Transactions.Add(transaction);
        }
        else if (destination is Deposit destDeposit)
        {
            if (destDeposit.IsBlocked)
                throw new Exception("Вклад назначения заблокирован.");
            source.Balance -= amount;
            destDeposit.Balance += amount;
            transaction.Description = $"Перевод с вклада {source.DepositNumber} на вклад {destDeposit.DepositNumber}";
            transaction.SourceDeposit = source;
            transaction.DestinationDeposit = destDeposit;
            destDeposit.Transactions.Add(transaction);
        }
        else
        {
            throw new Exception("Неверный тип назначения. Должен быть счёт или вклад.");
        }

        transaction.Id = _transactionRepo.GetAll().Any() ? _transactionRepo.GetAll().Max(t => t.Id) + 1 : 1;
        source.Transactions.Add(transaction);
        _transactionRepo.Add(transaction);

        _logRepo.Add(new Log
        {
            Action = $"Client {client.Login} transferred {amount} from deposit {source.DepositNumber}",
            UserLogin = client.Login,
            Role = "Client"
        });
    }

    // 5. История операций (все счета и вклады клиента)
    public IEnumerable<Transaction> GetTransactionHistory(Client client)
    {
        var allTransactions = new List<Transaction>();
        foreach (var acc in client.Accounts)
            allTransactions.AddRange(acc.Transactions);
        foreach (var dep in client.Deposits)
            allTransactions.AddRange(dep.Transactions);
        return allTransactions.OrderBy(t => t.Date);
    }

    // 6. Создание вклада
    public void CreateDeposit(Client client, Bank bank, decimal initialAmount)
    {
        if (!client.IsApprovedByManager)
            throw new Exception("Клиент не подтверждён менеджером.");
        if (initialAmount <= 0)
            throw new Exception("Начальная сумма должна быть положительной.");

        var deposit = new Deposit
        {
            Owner = client,
            Bank = bank,
            Balance = initialAmount,
            InterestRate = 5 // можно задавать или менять
        };
        deposit.Id = _depositRepo.GetAll().Any() ? _depositRepo.GetAll().Max(d => d.Id) + 1 : 1;
        _depositRepo.Add(deposit);
        client.Deposits.Add(deposit);

        _logRepo.Add(new Log
        {
            Action = $"Client {client.Login} created deposit {deposit.DepositNumber} with {initialAmount}",
            UserLogin = client.Login,
            Role = "Client"
        });
    }

    // 7. Закрытие вклада
    public void CloseDeposit(Client client, Deposit deposit)
    {
        if (deposit.Owner.Id != client.Id)
            throw new Exception("Это не ваш вклад.");
        if (deposit.IsBlocked)
            throw new Exception("Вклад заблокирован, закрытие невозможно.");
        if (deposit.Balance > 0)
            throw new Exception("Нельзя закрыть вклад с положительным балансом. Сначала переведите средства.");

        _depositRepo.Delete(deposit.Id);
        client.Deposits.Remove(deposit);

        _logRepo.Add(new Log
        {
            Action = $"Client {client.Login} closed deposit {deposit.DepositNumber}",
            UserLogin = client.Login,
            Role = "Client"
        });
    }

    // 8. Начисление процентов (накопление)
    public void AccrueInterest(Deposit deposit)
    {
        decimal interest = deposit.Balance * deposit.InterestRate / 100;
        deposit.Balance += interest;

        var transaction = new Transaction
        {
            Id = _transactionRepo.GetAll().Any() ? _transactionRepo.GetAll().Max(t => t.Id) + 1 : 1,
            Amount = interest,
            Description = $"Начисление процентов по вкладу {deposit.DepositNumber}",
            DestinationDeposit = deposit,
            Type = "Interest"
        };
        deposit.Transactions.Add(transaction);
        _transactionRepo.Add(transaction);

        _logRepo.Add(new Log
        {
            Action = $"Interest {interest} accrued on deposit {deposit.DepositNumber}",
            UserLogin = deposit.Owner.Login,
            Role = "Client"
        });
    }

    // 9. Подача заявки на зарплатный проект
    public void ApplyForSalary(Client client, Enterprise enterprise)
    {
        // Проверяем, нет ли уже неподтверждённой заявки
        if (_salaryRequestRepo.GetAll().Any(r => r.Client.Id == client.Id && r.Enterprise.Id == enterprise.Id && !r.IsApproved))
            throw new Exception("Уже есть неподтверждённая заявка для этого предприятия.");

        var request = new SalaryRequest
        {
            Client = client,
            Enterprise = enterprise,
            IsApproved = false,
            SalaryAmount = 50000 // можно запрашивать у пользователя
        };
        request.Id = _salaryRequestRepo.GetAll().Any() ? _salaryRequestRepo.GetAll().Max(r => r.Id) + 1 : 1;
        _salaryRequestRepo.Add(request);
        client.SalaryRequests.Add(request);
        enterprise.SalaryRequests.Add(request);

        _logRepo.Add(new Log
        {
            Action = $"Client {client.Login} applied for salary at {enterprise.Name}",
            UserLogin = client.Login,
            Role = "Client"
        });
    }

    // 10. Получение зарплаты (после подтверждения)
    public void ReceiveSalary(Client client, Account targetAccount, SalaryRequest request)
    {
        if (!request.IsApproved)
            throw new Exception("Заявка на зарплату не подтверждена менеджером.");
        if (targetAccount.IsBlocked)
            throw new Exception("Счёт для зачисления заблокирован.");

        targetAccount.Balance += request.SalaryAmount;

        var transaction = new Transaction
        {
            Id = _transactionRepo.GetAll().Any() ? _transactionRepo.GetAll().Max(t => t.Id) + 1 : 1,
            Amount = request.SalaryAmount,
            Description = $"Зарплата от {request.Enterprise.Name}",
            DestinationAccount = targetAccount,
            Type = "Salary"
        };
        targetAccount.Transactions.Add(transaction);
        _transactionRepo.Add(transaction);

        // Удаляем заявку после использования (или можно пометить)
        _salaryRequestRepo.Delete(request.Id);
        client.SalaryRequests.Remove(request);
        request.Enterprise.SalaryRequests.Remove(request);

        _logRepo.Add(new Log
        {
            Action = $"Client {client.Login} received salary {request.SalaryAmount} to account {targetAccount.AccountNumber}",
            UserLogin = client.Login,
            Role = "Client"
        });
    }
}