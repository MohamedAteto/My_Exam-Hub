using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class PaymentMethod
{
    public long Id { get; set; }

    public string? NameEn { get; set; }

    public string? NameAr { get; set; }

    public bool? IsActive { get; set; }
}
