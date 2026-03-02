using System;
using Dapper;
using Domain.DTOs;
using Infrastructure.Context;

namespace Infrastructure.Service;

public class PostStatisticsService
{
    private readonly DataContext _dataContext;
    public PostStatisticsService(DataContext dataContext)
    {
        _dataContext = dataContext;
    }
    public async Task<List<PostStatisticsDTO>> GetTop5PostsAsync()
    {
        using var db = _dataContext.CreateConnection();
        string sql = """
        SELECT p.Content,
               p.LikesCount,
               COUNT(c.CommentId) AS CommentsCount
          FROM Posts p
          LEFT JOIN Comments c ON c.PostId = p.PostId
         GROUP BY p.PostId, p.Content, p.LikesCount
         ORDER BY p.LikesCount DESC, CommentsCount DESC
         LIMIT 5
        """;
        var result = await db.QueryAsync<PostStatisticsDTO>(sql);
        return result.ToList();
    }

    public async Task<List<PostStatisticsDTO>> GetPostsWithMoreThan3CommentsAsync()
    {
        using var db = _dataContext.CreateConnection();
        string sql = """
        SELECT p.Content,
               p.LikesCount,
               COUNT(c.CommentId) AS CommentsCount
          FROM Posts p
          LEFT JOIN Comments c ON c.PostId = p.PostId
         GROUP BY p.PostId, p.Content, p.LikesCount
        HAVING COUNT(c.CommentId) > 3
         ORDER BY CommentsCount DESC
        """;
        var result = await db.QueryAsync<PostStatisticsDTO>(sql);
        return result.ToList();
    }
}
