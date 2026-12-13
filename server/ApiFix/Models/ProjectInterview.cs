using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class ProjectInterview
{
    public long Id { get; set; }

    public long ProjectId { get; set; }

    public int ProjectTypeId { get; set; }

    public long InterviewerId { get; set; }

    public byte InterviewOrder { get; set; }

    public byte Status { get; set; }

    public decimal? TotalScore { get; set; }

    public string? GeneralNotes { get; set; }

    public DateTime AssignedAt { get; set; }

    public DateTime? SubmittedAt { get; set; }

    public long CreatedByAccountId { get; set; }

    public DateTime? LastModifiedAt { get; set; }

    public virtual Account CreatedByAccount { get; set; } = null!;

    public virtual Account Interviewer { get; set; } = null!;

    public virtual ICollection<ProjectInterviewAudit> ProjectInterviewAudits { get; set; } = new List<ProjectInterviewAudit>();

    public virtual ICollection<ProjectInterviewCriterionScore> ProjectInterviewCriterionScores { get; set; } = new List<ProjectInterviewCriterionScore>();

    public virtual ProjectJudgingProfile ProjectJudgingProfile { get; set; } = null!;
}
