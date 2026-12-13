using System;
using System.Collections.Generic;

namespace QuizesApi.Models;

public partial class TblTransaction
{
    public long Id { get; set; }

    public long? TransactionTypeId { get; set; }

    public long? Quantity { get; set; }

    public DateTime? CreatedAt { get; set; }

    public long? AssignedByAccountId { get; set; }

    public long? AssignedToAccountId { get; set; }

    public long? StatusId { get; set; }
}
