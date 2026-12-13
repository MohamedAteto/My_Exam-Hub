using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class Vote
{
    public long Id { get; set; }

    public long? VoterId { get; set; }

    public long? CandidateId { get; set; }

    public long? PhaseId { get; set; }

    public long? ClassId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Candidate? Candidate { get; set; }

    public virtual TblClass? Class { get; set; }

    public virtual Phase? Phase { get; set; }

    public virtual Account? Voter { get; set; }
}
