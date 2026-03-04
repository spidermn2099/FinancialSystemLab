using System.Collections.Generic;
using System.Linq;
using FinancialSystemLab.Models;

namespace FinancialSystemLab.Repositories;

public class TransactionRepository : IRepository<Transaction>
{
    private static readonly List<Transaction> _transactions = new();

    public IEnumerable<Transaction> GetAll() => _transactions;

    public Transaction? GetById(int id) => _transactions.FirstOrDefault(t => t.Id == id);

    public void Add(Transaction transaction) => _transactions.Add(transaction);

    public void Update(Transaction transaction)
    {
        var existing = GetById(transaction.Id);
        if (existing != null)
        {
            _transactions.Remove(existing);
            _transactions.Add(transaction);
        }
    }

    public void Delete(int id) => _transactions.RemoveAll(t => t.Id == id);
}