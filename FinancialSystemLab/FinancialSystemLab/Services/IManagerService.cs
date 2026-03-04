using System.Collections.Generic;
using FinancialSystemLab.Models;

namespace FinancialSystemLab.Services;

public interface IManagerService
{
    void ApproveClientRegistration(int clientId);
    IEnumerable<Enterprise> GetAllEnterprisesWithEmployees();
    void AddEmployeeToEnterprise(int enterpriseId, int clientId);
    void RemoveEmployeeFromEnterprise(int enterpriseId, int clientId);
    void ApproveSalaryRequest(int requestId);
    void ToggleAccountBlock(int accountId);
    void ToggleDepositBlock(int depositId);
    IEnumerable<Transaction> GetAccountTransactionHistory(int accountId);
}