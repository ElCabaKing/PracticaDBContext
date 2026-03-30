using System;
using System.Collections.Generic;

namespace DBContext.Domain.Persistence;

public partial class HashtagPost
{
    public int Id { get; set; }

    public int HashtagId { get; set; }

    public int PostId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Hashtag Hashtag { get; set; } = null!;

    public virtual Post Post { get; set; } = null!;
}
