using System;
using Domain.Models;
using Infrastructure.Interface;
using Infrastructure.Context;
using Dapper;


namespace Infrastructure.Service;

public class PostService : IPostService
{
    private readonly DataContext _dataContext;
    public PostService(DataContext dataContext)
    {
        _dataContext = dataContext;
    }

    public async Task CreatePostAsync(Posts post)
    {
        using var db = _dataContext.CreateConnection();
        string sql = """
        INSERT INTO Posts (PostId, UserId, Content, CreationDate, LikesCount)
        VALUES (@PostId, @UserId, @Content, @CreationDate, @LikesCount)
        """;
        await db.ExecuteAsync(sql, post);
    }

    public async Task<List<Posts>> GetAllPostsAsync()
    {
        using var db = _dataContext.CreateConnection();
        var result = await db.QueryAsync<Posts>(
            "SELECT * FROM Posts ORDER BY CreationDate DESC");
        return result.ToList();
    }

    public async Task<Posts?> GetPostByIdAsync(int id)
    {
        using var db = _dataContext.CreateConnection();
        return await db.QueryFirstOrDefaultAsync<Posts>(
            "SELECT * FROM Posts WHERE PostId = @id", new { id });
    }

    public async Task UpdatePostAsync(Posts post)
    {
        using var db = _dataContext.CreateConnection();
        string sql = """
        UPDATE Posts
           SET Content    = @Content,
               LikesCount = @LikesCount
         WHERE PostId = @PostId
        """;
        await db.ExecuteAsync(sql, post);
    }

    public async Task DeletePostAsync(int id)
    {
        using var db = _dataContext.CreateConnection();
        await db.ExecuteAsync(
            "DELETE FROM Posts WHERE PostId = @id", new { id });
    }
}
