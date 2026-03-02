using System;
using Dapper;
using Domain.DTOs;
using Infrastructure.Context;

namespace Infrastructure.Service;

public class CommentUserStatistic
{

    private readonly DataContext _dataContext;

    public CommentUserStatistic(DataContext dataContext)
    {
        _dataContext = dataContext;
    }

    public async Task<List<CommentsUsersStatistics>> GetAllCommentsFromPostAsync(int postId)
    {
        using var db = _dataContext.CreateConnection();
        string sql = """
        SELECT u.Username, c.Content, c.CreationDate
          FROM Comments c
          JOIN Users u ON u.UserId = c.UserId
         WHERE c.PostId = @postId
         ORDER BY c.CreationDate
        """;
        var stat = await db.QueryAsync<CommentsUsersStatistics>(sql, new { postId });
        return stat.ToList();
    }


}
