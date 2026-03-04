using System;
using System.Linq;
using FinancialSystemLab.Models;
using FinancialSystemLab.Repositories;

namespace FinancialSystemLab.Services;

public class AuthService : IAuthService
{
    private readonly IRepository<User> _userRepo;
    private readonly IRepository<Log> _logRepo;

    public AuthService(IRepository<User> userRepo, IRepository<Log> logRepo)
    {
        _userRepo = userRepo;
        _logRepo = logRepo;
    }

    public User? Authenticate(string login, string password)
    {
        var user = _userRepo.GetAll().FirstOrDefault(u => u.Login == login && u.Password == password && u.IsActive);
        if (user != null)
        {
            _logRepo.Add(new Log
            {
                Action = $"User {login} logged in",
                UserLogin = login,
                Role = user.GetType().Name
            });
        }
        return user;
    }

    public void RegisterClient(Client client)
    {
        // Проверка уникальности логина
        if (_userRepo.GetAll().Any(u => u.Login == client.Login))
            throw new Exception("Login already exists");

        // Присвоение ID (простой способ: макс ID + 1)
        client.Id = _userRepo.GetAll().Any() ? _userRepo.GetAll().Max(u => u.Id) + 1 : 1;
        _userRepo.Add(client);
        _logRepo.Add(new Log
        {
            Action = $"Client {client.Login} registered, awaiting approval",
            UserLogin = client.Login,
            Role = "Client"
        });
    }
}