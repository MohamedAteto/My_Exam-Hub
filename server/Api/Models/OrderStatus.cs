using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class OrderStatus
{
    public long Id { get; set; }

    public string? NameEn { get; set; }

    public string? NameAr { get; set; }

    public int? DisplayOrder { get; set; }

    public bool? IsFinal { get; set; }
}
