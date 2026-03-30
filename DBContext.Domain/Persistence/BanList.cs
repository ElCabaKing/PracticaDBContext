using System;
using System.Collections.Generic;

namespace DBContext.Domain.Persistence;

public partial class BanList
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int BannedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User BannedByNavigation { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
