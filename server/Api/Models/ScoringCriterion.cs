using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class ScoringCriterion
{
    public int Id { get; set; }

    public int ProjectTypeId { get; set; }

    public string CriterionCode { get; set; } = null!;

    public string NameAr { get; set; } = null!;

    public string NameEn { get; set; } = null!;

    public string DescriptionAr { get; set; } = null!;

    public string DescriptionEn { get; set; } = null!;

    public decimal MaxScore { get; set; }

    public int SortOrder { get; set; }

    public virtual ICollection<CriterionScoreBand> CriterionScoreBands { get; set; } = new List<CriterionScoreBand>();

    public virtual ICollection<ProjectInterviewCriterionScore> ProjectInterviewCriterionScores { get; set; } = new List<ProjectInterviewCriterionScore>();

    public virtual ProjectType ProjectType { get; set; } = null!;
}
