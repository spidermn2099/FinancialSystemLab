using System.Collections.Generic;
using System.Linq;
using FinancialSystemLab.Models;

namespace FinancialSystemLab.Repositories;

public class UserRepository : IRepository<User>
{
    private static readonly List<User> _users = new();

    public IEnumerable<User> GetAll() => _users;
    public User? GetById(int id) => _users.FirstOrDefault(u => u.Id == id);
    public void Add(User user) => _users.Add(user);
    public void Update(User user)
    {
        var existing = GetById(user.Id);
        if (existing != null)
        {
            _users.Remove(existing);
            _users.Add(user);
        }
    }
    public void Delete(int id) => _users.RemoveAll(u => u.Id == id);
}