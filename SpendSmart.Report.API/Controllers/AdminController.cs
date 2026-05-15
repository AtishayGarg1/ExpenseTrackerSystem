using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpendSmart.Report.API.Data;

namespace SpendSmart.Report.API.Controllers
{
    [ApiController]
    [Route("api/reports/admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly ReportDbContext _context;

        public AdminController(ReportDbContext context)
        {
            _context = context;
        }

        [HttpGet("analytics")]
        public async Task<IActionResult> GetAnalytics()
        {
            var totalUsers = await _context.Users.CountAsync();
            var totalExpenses = await _context.Expenses.SumAsync(e => e.Amount);
            var totalIncome = await _context.Incomes.SumAsync(i => i.Amount);
            
            var platformStatus = "Healthy"; 

            return Ok(new
            {
                TotalUsers = totalUsers,
                TotalExpenses = totalExpenses,
                TotalIncome = totalIncome,
                PlatformStatus = platformStatus,
                LastUpdated = DateTime.UtcNow
            });
        }

        [HttpGet("audit-logs")]
        public async Task<IActionResult> GetAuditLogs()
        {
            var logs = await _context.AuditLogs
                .OrderByDescending(l => l.Timestamp)
                .Take(100)
                .ToListAsync();
            return Ok(logs);
        }

        [HttpGet("expenses")]
        public async Task<IActionResult> GetExpenses()
        {
            var expenses = await (from e in _context.Expenses
                                 join u in _context.Users on e.UserId equals u.UserId into userGroup
                                 from u in userGroup.DefaultIfEmpty()
                                 select new
                                 {
                                     e.ExpenseId,
                                     e.Amount,
                                     e.Currency,
                                     e.Description,
                                     e.Date,
                                     UserName = u != null ? u.FullName : "Unknown User",
                                     UserEmail = u != null ? u.Email : "N/A"
                                 })
                .OrderByDescending(e => e.Date)
                .Take(100)
                .ToListAsync();
            return Ok(expenses);
        }

        [HttpGet("incomes")]
        public async Task<IActionResult> GetIncomes()
        {
            var incomes = await (from i in _context.Incomes
                                join u in _context.Users on i.UserId equals u.UserId into userGroup
                                from u in userGroup.DefaultIfEmpty()
                                select new
                                {
                                    i.IncomeId,
                                    i.Amount,
                                    i.Currency,
                                    i.Source,
                                    i.Description,
                                    i.Date,
                                    UserName = u != null ? u.FullName : "Unknown User",
                                    UserEmail = u != null ? u.Email : "N/A"
                                })
                .OrderByDescending(i => i.Date)
                .Take(100)
                .ToListAsync();
            return Ok(incomes);
        }
    }
}
