using System.Collections.Generic;
using System.Linq;
using FinancialSystemLab.Models;

namespace FinancialSystemLab.Repositories;

public class BankRepository : IRepository<Bank>
{
    private static readonly List<Bank> _banks = new();
    public IEnumerable<Bank> GetAll() => _banks;
    public Bank? GetById(int id) => _banks.FirstOrDefault(b => b.Id == id);
    public void Add(Bank bank) => _banks.Add(bank);
    public void Update(Bank bank)
    {
        var existing = GetById(bank.Id);
        if (existing != null)
        {
            _banks.Remove(existing);
            _banks.Add(bank);
        }
    }
    public void Delete(int id) => _banks.RemoveAll(b => b.Id == id);
}