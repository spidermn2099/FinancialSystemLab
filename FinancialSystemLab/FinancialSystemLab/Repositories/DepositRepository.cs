using System.Collections.Generic;
using System.Linq;
using FinancialSystemLab.Models;

namespace FinancialSystemLab.Repositories;

public class DepositRepository : IRepository<Deposit>
{
    private static readonly List<Deposit> _deposits = new();

    public IEnumerable<Deposit> GetAll() => _deposits;

    public Deposit? GetById(int id) => _deposits.FirstOrDefault(d => d.Id == id);

    public void Add(Deposit deposit) => _deposits.Add(deposit);

    public void Update(Deposit deposit)
    {
        var existing = GetById(deposit.Id);
        if (existing != null)
        {
            _deposits.Remove(existing);
            _deposits.Add(deposit);
        }
    }

    public void Delete(int id) => _deposits.RemoveAll(d => d.Id == id);
}