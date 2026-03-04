using System;
using System.Collections.Generic;
using System.Transactions;

namespace FinancialSystemLab.Models;

public class Account
{
    public int Id { get; set; }
    public string AccountNumber { get; set; } = Guid.NewGuid().ToString().Substring(0, 8);
    public decimal Balance { get; set; }
    public bool IsBlocked { get; set; }
    public Client Owner { get; set; } = null!; // владелец (клиент)
    public Bank Bank { get; set; } = null!;
    public List<Transaction> Transactions { get; set; } = new();
}