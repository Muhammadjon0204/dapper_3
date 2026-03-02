using Dapper;
using Domain.Models;
using Infrastructure.Context;
using Infrastructure.Interface;

namespace Infrastructure.Service;

public class LikeService : ILikeService
{
    private readonly DataContext _dataContext;
    public LikeService(DataContext dataContext)
    {
        _dataContext = dataContext;
    }

    public async Task CreateLikeForPostAsync(Likes likes)
    {
        using var db = _dataContext.CreateConnection();
        string sql = """
            INSERT INTO Likes (LikeId, UserId, PostId, LikeDate)
            VALUES (@LikeId, @UserId, @PostId, @LikeDate)
            """;
        await db.ExecuteAsync(sql, likes);
    }

    public async Task<int> GetLikesFromPost(int postId)
    {
        using var db = _dataContext.CreateConnection();
        return await db.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM Likes WHERE PostId = @postId", new { postId });
    }

    public async Task<int> DeleteLikesFromPost(int postId)
    {
        using var db = _dataContext.CreateConnection();
        return await db.ExecuteAsync(
            "DELETE FROM Likes WHERE PostId = @postId", new { postId });
    }
}