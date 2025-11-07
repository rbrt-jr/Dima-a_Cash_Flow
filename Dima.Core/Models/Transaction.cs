using Dima.Core.Enums;

namespace Dima.Core.Models;

public class Transaction
{
    public int Id { get; set; }
    public string Title { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? PaidOrReceivedAt { get; set; }

    public ETransactionType Type { get; set; } = ETransactionType.Withdraw;
    public decimal Amount { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    
    public string UserId { get; set; } = string.Empty;
}