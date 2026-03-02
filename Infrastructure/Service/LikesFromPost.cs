using System;
using Dapper;
using Domain.DTOs;
using Infrastructure.Context;

namespace Infrastructure.Service;

public class LikesFromPost
{

    private readonly DataContext _dataContext;
    public LikesFromPost(DataContext dataContext)
    {
        _dataContext = dataContext;
    }

    public async Task<LikesCountFromCurrentPost> GetLikesForPost(int PostId)
    {
        using var db = _dataContext.CreateConnection();
        string sql = "Select p.Content , p.LikesCount from Posts where PostId = @PostId";
        var post = await db.QueryAsync<LikesCountFromCurrentPost>(sql);
        return (LikesCountFromCurrentPost)post;
    }

}
