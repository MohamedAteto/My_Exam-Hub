using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class DishOptionGroup
{
    public long Id { get; set; }

    public long? DishId { get; set; }

    public string? NameEn { get; set; }

    public string? NameAr { get; set; }

    public bool? IsRequired { get; set; }

    public int? MinSelections { get; set; }

    public int? MaxSelections { get; set; }

    public bool? IsActive { get; set; }
}
