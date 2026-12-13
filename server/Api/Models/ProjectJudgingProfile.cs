using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class ProjectJudgingProfile
{
    public long ProjectId { get; set; }

    public int ProjectTypeId { get; set; }

    public string? ProjectCode { get; set; }

    public DateTime CreatedAt { get; set; }

    public long? CreatedByAccountId { get; set; }

    public virtual Account? CreatedByAccount { get; set; }

    public virtual Project Project { get; set; } = null!;

    public virtual ICollection<ProjectInterview> ProjectInterviews { get; set; } = new List<ProjectInterview>();

    public virtual ProjectType ProjectType { get; set; } = null!;
}
