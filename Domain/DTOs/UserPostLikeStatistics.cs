using System;

namespace Domain.DTOs;

public class UserPostLikeStatistics
{

    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int LikesCount { get; set; }

}
