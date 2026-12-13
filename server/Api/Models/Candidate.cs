using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class Candidate
{
    public long Id { get; set; }

    public long? AccountId { get; set; }

    public long? PhaseId { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public bool? IsWinner { get; set; }

    public virtual Account? Account { get; set; }

    public virtual Phase? Phase { get; set; }

    public virtual ICollection<Vote> Votes { get; set; } = new List<Vote>();
}
