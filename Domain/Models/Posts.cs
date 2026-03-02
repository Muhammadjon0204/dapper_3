using System;

namespace Domain.Models;

public class Posts
{

    public int PostId { get; set; }
    public int UserId { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreationDate { get; set; } = DateTime.Now;
    public int LikeCount { get; set; } = 0;

}
