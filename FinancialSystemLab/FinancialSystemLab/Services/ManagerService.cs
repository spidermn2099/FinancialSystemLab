using System;
using System.Collections.Generic;
using System.Linq;
using FinancialSystemLab.Models;
using FinancialSystemLab.Repositories;

namespace FinancialSystemLab.Services;

public class ManagerService : IManagerService
{
    private readonly IRepository<User> _userRepo;
    private readonly IRepository<Client> _clientRepo; // можно получать из _userRepo, но для удобства добавим
    private readonly IRepository<Enterprise> _enterpriseRepo;
    private readonly IRepository<SalaryRequest> _salaryRequestRepo;
    private readonly IRepository<Account> _accountRepo;
    private readonly IRepository<Deposit> _depositRepo;
    private readonly IRepository<Log> _logRepo;

    public ManagerService(
        IRepository<User> userRepo,
        IRepository<Enterprise> enterpriseRepo,
        IRepository<SalaryRequest> salaryRequestRepo,
        IRepository<Account> accountRepo,
        IRepository<Deposit> depositRepo,
        IRepository<Log> logRepo)
    {
        _userRepo = userRepo;
        _enterpriseRepo = enterpriseRepo;
        _salaryRequestRepo = salaryRequestRepo;
        _accountRepo = accountRepo;
        _depositRepo = depositRepo;
        _logRepo = logRepo;
    }

    public void ApproveClientRegistration(int clientId)
    {
        var client = _userRepo.GetById(clientId) as Client;
        if (client == null)
            throw new Exception("Client not found.");
        client.IsApprovedByManager = true;
        _userRepo.Update(client);
        _logRepo.Add(new Log
        {
            Action = $"Manager approved client {client.Login}",
            UserLogin = "manager", // в реальности нужно передавать текущего менеджера
            Role = "Manager"
        });
    }

    public IEnumerable<Enterprise> GetAllEnterprisesWithEmployees() => _enterpriseRepo.GetAll();

    public void AddEmployeeToEnterprise(int enterpriseId, int clientId)
    {
        var enterprise = _enterpriseRepo.GetById(enterpriseId);
        if (enterprise == null)
            throw new Exception("Enterprise not found.");
        var client = _userRepo.GetById(clientId) as Client;
        if (client == null)
            throw new Exception("Client not found.");
        if (!client.IsApprovedByManager)
            throw new Exception("Client is not approved.");
        if (enterprise.Employees.Any(e => e.Id == clientId))
            throw new Exception("Client already works in this enterprise.");

        enterprise.Employees.Add(client);
        client.Enterprise = enterprise;
        _logRepo.Add(new Log
        {
            Action = $"Manager added client {client.Login} to enterprise {enterprise.Name}",
            UserLogin = "manager",
            Role = "Manager"
        });
    }

    public void RemoveEmployeeFromEnterprise(int enterpriseId, int clientId)
    {
        var enterprise = _enterpriseRepo.GetById(enterpriseId);
        if (enterprise == null)
            throw new Exception("Enterprise not found.");
        var client = enterprise.Employees.FirstOrDefault(c => c.Id == clientId);
        if (client == null)
            throw new Exception("Client not found in this enterprise.");

        enterprise.Employees.Remove(client);
        client.Enterprise = null;
        _logRepo.Add(new Log
        {
            Action = $"Manager removed client {client.Login} from enterprise {enterprise.Name}",
            UserLogin = "manager",
            Role = "Manager"
        });
    }

    public void ApproveSalaryRequest(int requestId)
    {
        var request = _salaryRequestRepo.GetById(requestId);
        if (request == null)
            throw new Exception("Salary request not found.");
        request.IsApproved = true;
        _salaryRequestRepo.Update(request);
        _logRepo.Add(new Log
        {
            Action = $"Manager approved salary request {requestId} for client {request.Client.Login}",
            UserLogin = "manager",
            Role = "Manager"
        });
    }

    public void ToggleAccountBlock(int accountId)
    {
        var account = _accountRepo.GetById(accountId);
        if (account == null)
            throw new Exception("Account not found.");
        account.IsBlocked = !account.IsBlocked;
        _accountRepo.Update(account);
        _logRepo.Add(new Log
        {
            Action = $"Manager {(account.IsBlocked ? "blocked" : "unblocked")} account {account.AccountNumber}",
            UserLogin = "manager",
            Role = "Manager"
        });
    }

    public void ToggleDepositBlock(int depositId)
    {
        var deposit = _depositRepo.GetById(depositId);
        if (deposit == null)
            throw new Exception("Deposit not found.");
        deposit.IsBlocked = !deposit.IsBlocked;
        _depositRepo.Update(deposit);
        _logRepo.Add(new Log
        {
            Action = $"Manager {(deposit.IsBlocked ? "blocked" : "unblocked")} deposit {deposit.DepositNumber}",
            UserLogin = "manager",
            Role = "Manager"
        });
    }

    public IEnumerable<Transaction> GetAccountTransactionHistory(int accountId)
    {
        var account = _accountRepo.GetById(accountId);
        if (account == null)
            throw new Exception("Account not found.");
        return account.Transactions;
    }
}