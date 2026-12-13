using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class RewardSetting
{
    public long Id { get; set; }

    public string? RewardTitle { get; set; }

    public int? BussinessEntityId { get; set; }

    public int? Points { get; set; }
}
