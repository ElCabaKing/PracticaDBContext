using System;
using System.Collections.Generic;

namespace DBContext.Domain.Persistence;

public partial class Post
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string Content { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public string? MediaUrl { get; set; }

    public string? MediaType { get; set; }

    public bool? IsSensitive { get; set; }

    public bool? IsOutstanding { get; set; }

    public int? ReplyTo { get; set; }

    public int? RepostOf { get; set; }

    public virtual ICollection<CommentList> CommentLists { get; set; } = new List<CommentList>();

    public virtual ICollection<HashtagPost> HashtagPosts { get; set; } = new List<HashtagPost>();

    public virtual ICollection<Post> InverseReplyToNavigation { get; set; } = new List<Post>();

    public virtual ICollection<Post> InverseRepostOfNavigation { get; set; } = new List<Post>();

    public virtual ICollection<LikeList> LikeLists { get; set; } = new List<LikeList>();

    public virtual Post? ReplyToNavigation { get; set; }

    public virtual Post? RepostOfNavigation { get; set; }

    public virtual ICollection<Survey> Surveys { get; set; } = new List<Survey>();

    public virtual User User { get; set; } = null!;
}
