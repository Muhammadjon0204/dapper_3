using System;
using Dapper;
using Domain.DTOs;
using Infrastructure.Context;

namespace Infrastructure.Service;

public class UserPostLikeStatisticService
{

    private readonly DataContext _dataContext;
    public UserPostLikeStatisticService(DataContext dataContext)
    {
        _dataContext = dataContext;
    }

    public async Task<UserPostLikeStatistics> GetUserStatisticAsync(int UserId)
    {
        using var db = _dataContext.CreateConnection();
        string sql = @"Select u.Username , u.FullName , p.Content , p.LikesCount 
                       from users u
                       join posts p on p.UserId = u.UserId
                       order by LikesCount";
        var userStat = await db.QueryFirstOrDefaultAsync<UserPostLikeStatistics>(sql);
        return userStat;
    }

}
