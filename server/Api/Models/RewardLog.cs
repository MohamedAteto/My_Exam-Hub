using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class RewardLog
{
    public long Id { get; set; }

    public int? RewardSettingId { get; set; }

    public DateTime? LogDate { get; set; }

    public long? AssignedToAccId { get; set; }

    public long? AssignedByAccId { get; set; }

    public int? Points { get; set; }

    public string? Notes { get; set; }
}
