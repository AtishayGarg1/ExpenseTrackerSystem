using MassTransit;
using SpendSmart.Report.API.Data;
using SpendSmart.Shared.Events;

namespace SpendSmart.Report.API.Consumers
{
    public class UserRegisteredConsumer : IConsumer<UserRegisteredEvent>
    {
        private readonly ReportDbContext _context;
        public UserRegisteredConsumer(ReportDbContext context) => _context = context;

        public async Task Consume(ConsumeContext<UserRegisteredEvent> context)
        {
            var user = new User
            {
                UserId = context.Message.UserId,
                FullName = context.Message.FullName,
                Email = context.Message.Email,
                Role = "User",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _context.Users.Add(user);

            // Audit Log
            _context.AuditLogs.Add(new AuditLog
            {
                Action = "USER_REGISTERED",
                Actor = context.Message.Email,
                Timestamp = DateTime.UtcNow,
                Data = $"User {context.Message.UserId} registered on platform."
            });

            await _context.SaveChangesAsync();
        }
    }

    public class ExpenseAddedConsumer : IConsumer<ExpenseAddedEvent>
    {
        private readonly ReportDbContext _context;
        public ExpenseAddedConsumer(ReportDbContext context) => _context = context;

        public async Task Consume(ConsumeContext<ExpenseAddedEvent> context)
        {
            var expense = new Expense
            {
                ExpenseId = context.Message.ExpenseId,
                UserId = context.Message.UserId,
                Amount = context.Message.Amount,
                Date = context.Message.Date,
                CategoryId = context.Message.CategoryId
            };
            _context.Expenses.Add(expense);

            // Audit Log
            _context.AuditLogs.Add(new AuditLog
            {
                Action = "TRANSACTION_EXPENSE",
                Actor = $"User_{context.Message.UserId}",
                Timestamp = DateTime.UtcNow,
                Data = $"Expense of {context.Message.Amount} added (ID: {context.Message.ExpenseId})"
            });

            await _context.SaveChangesAsync();
        }
    }

    public class IncomeAddedConsumer : IConsumer<IncomeAddedEvent>
    {
        private readonly ReportDbContext _context;
        public IncomeAddedConsumer(ReportDbContext context) => _context = context;

        public async Task Consume(ConsumeContext<IncomeAddedEvent> context)
        {
            var income = new Income
            {
                IncomeId = context.Message.IncomeId,
                UserId = context.Message.UserId,
                Amount = context.Message.Amount,
                Source = context.Message.Source,
                Date = context.Message.Date
            };
            _context.Incomes.Add(income);

            // Audit Log
            _context.AuditLogs.Add(new AuditLog
            {
                Action = "TRANSACTION_INCOME",
                Actor = $"User_{context.Message.UserId}",
                Timestamp = DateTime.UtcNow,
                Data = $"Income from {context.Message.Source} of {context.Message.Amount} added (ID: {context.Message.IncomeId})"
            });

            await _context.SaveChangesAsync();
        }
    }
}
