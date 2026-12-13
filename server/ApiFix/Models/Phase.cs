using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class Phase
{
    public long Id { get; set; }

    public long? ElectionId { get; set; }

    public long? ClassId { get; set; }

    public long? CommitteeId { get; set; }

    public long? StatusId { get; set; }

    public int? RoundNo { get; set; }

    public DateTime? NominationDeadline { get; set; }

    public DateTime? VotingDeadline { get; set; }

    public DateTime? VotingEndedAt { get; set; }

    public virtual ICollection<Candidate> Candidates { get; set; } = new List<Candidate>();

    public virtual TblClass? Class { get; set; }

    public virtual Status? Committee { get; set; }

    public virtual Election? Election { get; set; }

    public virtual Status? Status { get; set; }

    public virtual ICollection<Vote> Votes { get; set; } = new List<Vote>();
}
