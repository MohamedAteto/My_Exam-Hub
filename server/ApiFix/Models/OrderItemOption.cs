using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class OrderItemOption
{
    public long Id { get; set; }

    public long? OrderItemId { get; set; }

    public long? DishOptionId { get; set; }

    public string? OptionName { get; set; }

    public decimal? AdditionalPrice { get; set; }

    public int? Quantity { get; set; }
}
