using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class Category
{
    public long Id { get; set; }

    public string? NameEn { get; set; }

    public string? NameAr { get; set; }

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    public bool? IsActive { get; set; }

    public int? DisplayOrder { get; set; }
}
