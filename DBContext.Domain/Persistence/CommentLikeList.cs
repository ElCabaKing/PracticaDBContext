using System;
using System.Collections.Generic;

namespace DBContext.Domain.Persistence;

public partial class CommentLikeList
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int CommentId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual CommentList Comment { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
