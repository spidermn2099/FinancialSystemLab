using System.Collections.Generic;
using System.Linq;
using FinancialSystemLab.Models;

namespace FinancialSystemLab.Repositories;

public class AccountRepository : IRepository<Account>
{
    private static readonly List<Account> _accounts = new();

    public IEnumerable<Account> GetAll() => _accounts;

    public Account? GetById(int id) => _accounts.FirstOrDefault(a => a.Id == id);

    public void Add(Account account) => _accounts.Add(account);

    public void Update(Account account)
    {
        var existing = GetById(account.Id);
        if (existing != null)
        {
            _accounts.Remove(existing);
            _accounts.Add(account);
        }
    }

    public void Delete(int id) => _accounts.RemoveAll(a => a.Id == id);
}