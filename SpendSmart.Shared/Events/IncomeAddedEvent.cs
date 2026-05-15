namespace SpendSmart.Shared.Events
{
    public interface IncomeAddedEvent
    {
        int IncomeId { get; }
        int UserId { get; }
        string Source { get; }
        decimal Amount { get; }
        DateTime Date { get; }
    }
}
