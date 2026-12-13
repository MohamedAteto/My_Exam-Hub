using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class VwTrialGrade
{
    public long AccountId { get; set; }

    public long CourseRoundId { get; set; }

    public string TrialGrade { get; set; } = null!;
}
