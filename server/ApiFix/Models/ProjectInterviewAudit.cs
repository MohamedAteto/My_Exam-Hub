using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class ProjectInterviewAudit
{
    public long Id { get; set; }

    public long ProjectInterviewId { get; set; }

    public long ActorAccountId { get; set; }

    public string ActionCode { get; set; } = null!;

    public byte? PreviousStatus { get; set; }

    public byte? NewStatus { get; set; }

    public string? Details { get; set; }

    public DateTime OccurredAt { get; set; }

    public virtual Account ActorAccount { get; set; } = null!;

    public virtual ProjectInterview ProjectInterview { get; set; } = null!;
}
