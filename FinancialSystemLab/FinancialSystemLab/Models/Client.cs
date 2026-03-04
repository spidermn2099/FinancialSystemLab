using System.Collections.Generic;
using System.Security.Principal;

namespace FinancialSystemLab.Models;

public class Client : User
{
    public bool IsApprovedByManager { get; set; }
    public List<Account> Accounts { get; set; } = new();
    public List<Deposit> Deposits { get; set; } = new();
    public List<SalaryRequest> SalaryRequests { get; set; } = new();
    public Enterprise? Enterprise { get; set; }
}