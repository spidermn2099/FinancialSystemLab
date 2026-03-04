using FinancialSystemLab.Models;

namespace FinancialSystemLab.Services;

public interface IAuthService
{
    User? Authenticate(string login, string password);
    void RegisterClient(Client client);
}