using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class OrderItem
{
    public long Id { get; set; }

    public long? OrderId { get; set; }

    public long? DishId { get; set; }

    public string? DishName { get; set; }

    public decimal? UnitPrice { get; set; }

    public int? Quantity { get; set; }

    public decimal? TotalPrice { get; set; }

    public string? Notes { get; set; }

    public string? Status { get; set; }
}
