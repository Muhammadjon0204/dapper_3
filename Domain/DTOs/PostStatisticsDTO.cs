using System;

namespace Domain.DTOs;

public class PostStatisticsDTO
{

    public string Content { get; set; } = string.Empty;
    public int LikesCount { get; set; }
    public int CommentsCount { get; set; }

}
