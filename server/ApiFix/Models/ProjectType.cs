using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class ProjectType
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string NameEn { get; set; } = null!;

    public string NameAr { get; set; } = null!;

    public virtual ICollection<ProjectJudgingProfile> ProjectJudgingProfiles { get; set; } = new List<ProjectJudgingProfile>();

    public virtual ICollection<ScoringCriterion> ScoringCriteria { get; set; } = new List<ScoringCriterion>();
}
