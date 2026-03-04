using System;
using System.Collections.Generic;
using System.Transactions;

namespace FinancialSystemLab.Models;

public class Deposit
{
    public int Id { get; set; }
    public string DepositNumber { get; set; } = Guid.NewGuid().ToString().Substring(0, 8);
    public decimal Balance { get; set; }
    public decimal InterestRate { get; set; } = 5; // процентная ставка
    public bool IsBlocked { get; set; }
    public Client Owner { get; set; } = null!;
    public Bank Bank { get; set; } = null!;
    public List<Transaction> Transactions { get; set; } = new();
}