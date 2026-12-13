using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class TblClass
{
    public long Id { get; set; }

    public string ClassName { get; set; } = null!;

    public long GradeId { get; set; }

    public long StatusId { get; set; }

    public virtual ICollection<Phase> Phases { get; set; } = new List<Phase>();

    public virtual ICollection<ReviewerSupervisorClassAssignment> ReviewerSupervisorClassAssignments { get; set; } = new List<ReviewerSupervisorClassAssignment>();

    public virtual ICollection<Vote> Votes { get; set; } = new List<Vote>();
}
