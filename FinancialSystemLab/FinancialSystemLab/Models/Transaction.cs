using System;

namespace FinancialSystemLab.Models;

public class Transaction
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public Account? SourceAccount { get; set; }
    public Account? DestinationAccount { get; set; }
    public Deposit? SourceDeposit { get; set; }
    public Deposit? DestinationDeposit { get; set; }
    public string Type { get; set; } = string.Empty; // "Transfer", "Salary", "DepositInterest", etc.
}