using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class TranscationType
{
    public long Id { get; set; }

    public long? BusinessEntityId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public decimal? Unit { get; set; }

    public int? Sign { get; set; }

    public int? Stock { get; set; }

    public long? OrderNo { get; set; }
}
