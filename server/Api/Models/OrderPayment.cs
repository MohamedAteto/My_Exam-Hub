using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class OrderPayment
{
    public long Id { get; set; }

    public long? OrderId { get; set; }

    public long? PaymentMethodId { get; set; }

    public decimal? Amount { get; set; }

    public string? Status { get; set; }

    public long? ReceivedBy { get; set; }

    public string? TransactionReference { get; set; }

    public DateTime? PaidAt { get; set; }

    public DateTime? CreatedAt { get; set; }
}
