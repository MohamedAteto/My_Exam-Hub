using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class CriterionScoreBand
{
    public int Id { get; set; }

    public int CriterionId { get; set; }

    public string LevelCode { get; set; } = null!;

    public string LevelNameEn { get; set; } = null!;

    public string LevelNameAr { get; set; } = null!;

    public decimal MinScore { get; set; }

    public decimal MaxScore { get; set; }

    public int SortOrder { get; set; }

    public virtual ScoringCriterion Criterion { get; set; } = null!;
}
