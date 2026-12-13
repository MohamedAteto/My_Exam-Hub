using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class Dish
{
    public long Id { get; set; }

    public long? CategoryId { get; set; }

    public string? NameEn { get; set; }

    public string? NameAr { get; set; }

    public string? DescriptionEn { get; set; }

    public string? DescriptionAr { get; set; }

    public decimal? Price { get; set; }

    public string? ImageUrl { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsAvailable { get; set; }

    public long? CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }
}
