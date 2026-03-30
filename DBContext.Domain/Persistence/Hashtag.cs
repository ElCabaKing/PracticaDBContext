using System;
using System.Collections.Generic;

namespace DBContext.Domain.Persistence;

public partial class Hashtag
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<HashtagPost> HashtagPosts { get; set; } = new List<HashtagPost>();
}
