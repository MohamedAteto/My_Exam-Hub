using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class TblBusinessEntity
{
    public long Id { get; set; }

    public string? BusinessEntity { get; set; }

    public int? OrderNo { get; set; }

    public string? Url { get; set; }
}
