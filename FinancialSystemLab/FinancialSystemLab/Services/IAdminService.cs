using System.Collections.Generic;
using FinancialSystemLab.Models;

namespace FinancialSystemLab.Services;

public interface IAdminService
{
    IEnumerable<Log> GetAllLogs();
    void CancelAction(int logId);
}