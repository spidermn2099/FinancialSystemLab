namespace FinancialSystemLab.Models;

public class SalaryRequest
{
    public int Id { get; set; }
    public Client Client { get; set; } = null!;
    public Enterprise Enterprise { get; set; } = null!;
    public bool IsApproved { get; set; }
    public decimal SalaryAmount { get; set; } = 50000; // сумма зарплаты
}