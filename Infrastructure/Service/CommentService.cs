using System;
using Infrastructure.Interface;
using Infrastructure.Context;
using Dapper;
using Domain.Models;


namespace Infrastructure.Service;

public class CommentService : ICommentService
{
    private readonly DataContext _dataContext;

    public CommentService(DataContext dataContext)
    {
        _dataContext = dataContext;
    }

    public async Task CreateCommentForPostAsync(int userId, int postId, string content)
    {
        using var db = _dataContext.CreateConnection();
        string sql = """
        INSERT INTO Comments (UserId, PostId, Content, CreationDate)
        VALUES (@userId, @postId, @content, @date)
        """;
        await db.ExecuteAsync(sql, new { userId, postId, content, date = DateTime.Today });
    }


    public async Task DeleteCommentFromPostAsync(int commentId)
    {
        using var db = _dataContext.CreateConnection();
        await db.ExecuteAsync(
            "DELETE FROM Comments WHERE CommentId = @commentId", new { commentId });
    }

}
