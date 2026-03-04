using System.Collections.Generic;
using FinancialSystemLab.Models;

namespace FinancialSystemLab.Services;

public interface IClientService
{
    void OpenAccount(Client client, Bank bank);
    void CloseAccount(Client client, Account account);
    void TransferFromAccount(Client client, Account source, decimal amount, object destination);
    void TransferFromDeposit(Client client, Deposit source, decimal amount, object destination);
    IEnumerable<Transaction> GetTransactionHistory(Client client);
    void CreateDeposit(Client client, Bank bank, decimal initialAmount);
    void CloseDeposit(Client client, Deposit deposit);
    void AccrueInterest(Deposit deposit);
    void ApplyForSalary(Client client, Enterprise enterprise);
    void ReceiveSalary(Client client, Account targetAccount, SalaryRequest request);
}