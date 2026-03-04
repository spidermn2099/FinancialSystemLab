using System;

namespace FinancialSystemLab.Models;

public class Log
{
    public int Id { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public string Action { get; set; } = string.Empty;
    public string UserLogin { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsCanceled { get; set; }
}