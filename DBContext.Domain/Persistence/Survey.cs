using System;
using System.Collections.Generic;

namespace DBContext.Domain.Persistence;

public partial class Survey
{
    public int Id { get; set; }

    public string Question { get; set; } = null!;

    public string Options { get; set; } = null!;

    public int PostId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Post Post { get; set; } = null!;
}
