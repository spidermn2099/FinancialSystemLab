using System.Collections.Generic;
using System.Linq;
using FinancialSystemLab.Models;

namespace FinancialSystemLab.Repositories;

public class EnterpriseRepository : IRepository<Enterprise>
{
    private static readonly List<Enterprise> _enterprises = new();

    public IEnumerable<Enterprise> GetAll() => _enterprises;

    public Enterprise? GetById(int id) => _enterprises.FirstOrDefault(e => e.Id == id);

    public void Add(Enterprise enterprise) => _enterprises.Add(enterprise);

    public void Update(Enterprise enterprise)
    {
        var existing = GetById(enterprise.Id);
        if (existing != null)
        {
            _enterprises.Remove(existing);
            _enterprises.Add(enterprise);
        }
    }

    public void Delete(int id) => _enterprises.RemoveAll(e => e.Id == id);
}