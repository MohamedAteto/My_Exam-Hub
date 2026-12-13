using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class DishOption
{
    public long Id { get; set; }

    public long? DishOptionGroupId { get; set; }

    public string? NameEn { get; set; }

    public string? NameAr { get; set; }

    public decimal? AdditionalPrice { get; set; }

    public bool? IsActive { get; set; }
}
