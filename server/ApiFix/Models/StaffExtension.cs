using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class StaffExtension
{
    public long Id { get; set; }

    public DateOnly? DateofEmployment { get; set; }

    public long AccountId { get; set; }

    public int? FingerPrintUserId { get; set; }

    public long? DepartmentStatusId { get; set; }

    public long? StatusId { get; set; }

    public string? Macaddress { get; set; }

    public string? HostName { get; set; }
}
