using System.Collections.Generic;

namespace FinancialSystemLab.Models;

public class Enterprise
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<Client> Employees { get; set; } = new(); // сотрудники
    public List<SalaryRequest> SalaryRequests { get; set; } = new(); // заявки на зарплату
}