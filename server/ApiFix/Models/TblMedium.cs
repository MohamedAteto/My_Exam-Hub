using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class TblMedium
{
    public long Id { get; set; }

    public string? TableName { get; set; }

    public long? TableId { get; set; }

    public string? FilePath { get; set; }

    public long MediaTypeStatusId { get; set; }

    public int DisplayOrder { get; set; }
}
