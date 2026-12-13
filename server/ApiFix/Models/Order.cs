using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class Order
{
    public long Id { get; set; }

    public string? OrderNumber { get; set; }

    public long? CustomerAccountId { get; set; }

    public long? CreatedBy { get; set; }

    public long? AssignedKitchenAccountId { get; set; }

    public long? StatusId { get; set; }

    public decimal? Subtotal { get; set; }

    public decimal? DiscountAmount { get; set; }

    public decimal? TaxAmount { get; set; }

    public decimal? TotalAmount { get; set; }

    public string? Notes { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? CompletedAt { get; set; }
}
