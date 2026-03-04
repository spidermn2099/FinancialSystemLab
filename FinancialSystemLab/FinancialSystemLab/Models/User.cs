using System;

namespace FinancialSystemLab.Models;

public abstract class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty; // В реальном проекте хранить хэш
    public bool IsActive { get; set; } = true;
}