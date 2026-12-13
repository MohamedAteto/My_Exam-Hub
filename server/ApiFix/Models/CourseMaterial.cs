using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class CourseMaterial
{
    public long Id { get; set; }

    public long? CourseRoundId { get; set; }

    public long? CreatedByAccountId { get; set; }

    public long? WeekId { get; set; }

    public long? ParentMaterialId { get; set; }

    public long? StatusId { get; set; }

    public long? MaterialTypeStatusId { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public string? Link { get; set; }

    public string? MeetingId { get; set; }

    public string? MeetingPassword { get; set; }

    public decimal? Score { get; set; }

    public bool VisibleToStudents { get; set; }

    public DateTime? ScheduledCreationAtUtc { get; set; }

    public string? ZoomCreationStatus { get; set; }

    public string? ZoomCreationError { get; set; }

    public int? ZoomDurationMinutes { get; set; }

    public DateTime? ZoomStartTimeUtc { get; set; }

    public virtual CourseRound? CourseRound { get; set; }
}
