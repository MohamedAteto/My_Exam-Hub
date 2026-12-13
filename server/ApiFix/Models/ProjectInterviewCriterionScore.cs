using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class ProjectInterviewCriterionScore
{
    public long Id { get; set; }

    public long ProjectInterviewId { get; set; }

    public int ProjectTypeId { get; set; }

    public int CriterionId { get; set; }

    public decimal CriterionMaxScore { get; set; }

    public decimal Score { get; set; }

    public string? Notes { get; set; }

    public DateTime ScoredAt { get; set; }

    public virtual ProjectInterview ProjectInterview { get; set; } = null!;

    public virtual ScoringCriterion ScoringCriterion { get; set; } = null!;
}
