using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class Election
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? ArchivedAt { get; set; }

    public string? SchoolStage { get; set; }

    public int? SchoolRound { get; set; }

    public DateTime? SchoolDeadline { get; set; }

    public DateTime? SchoolStageUpdatedAt { get; set; }

    public bool? SchoolAnnounced { get; set; }

    public DateTime? SchoolAnnouncedAt { get; set; }

    public virtual ICollection<Phase> Phases { get; set; } = new List<Phase>();
}
