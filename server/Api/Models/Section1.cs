using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class Section1
{
    public long Id { get; set; }

    public long? ParentSectionId { get; set; }

    public long? VersionOfSectionId { get; set; }

    public long? DepartmentStatusId { get; set; }

    public long? SectionTypeStatusId { get; set; }

    public string? Title { get; set; }

    public string? Content { get; set; }

    public int? DisplayOrder { get; set; }

    public long? PublishStatusId { get; set; }

    public long? StatusId { get; set; }

    public DateTime? PublishedAt { get; set; }

    public long? CreatedByAccountId { get; set; }

    public long? EditedByAccountId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? Slug { get; set; }

    public bool? ShowInNavigation { get; set; }

    public bool RequiresApproval { get; set; }
}
