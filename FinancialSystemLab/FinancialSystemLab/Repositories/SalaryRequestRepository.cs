using System.Collections.Generic;
using System.Linq;
using FinancialSystemLab.Models;

namespace FinancialSystemLab.Repositories;

public class SalaryRequestRepository : IRepository<SalaryRequest>
{
    private static readonly List<SalaryRequest> _salaryRequests = new();

    public IEnumerable<SalaryRequest> GetAll() => _salaryRequests;

    public SalaryRequest? GetById(int id) => _salaryRequests.FirstOrDefault(sr => sr.Id == id);

    public void Add(SalaryRequest request) => _salaryRequests.Add(request);

    public void Update(SalaryRequest request)
    {
        var existing = GetById(request.Id);
        if (existing != null)
        {
            _salaryRequests.Remove(existing);
            _salaryRequests.Add(request);
        }
    }

    public void Delete(int id) => _salaryRequests.RemoveAll(sr => sr.Id == id);
}