using System;
using System.Collections.Generic;

namespace DBContext.Domain.Persistence;

public partial class FollowList
{
    public int Id { get; set; }

    public int FollowerId { get; set; }

    public int FollowingId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User Follower { get; set; } = null!;

    public virtual User Following { get; set; } = null!;
}
