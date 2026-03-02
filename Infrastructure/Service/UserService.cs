using System;
using Domain.Models;
using Infrastructure.Interface;
using Infrastructure.Context;
using Dapper;


namespace Infrastructure.Service;

public class UserService : IUserService
{
    private readonly DataContext _dataContext;

    public UserService(DataContext dataContext)
    {
        _dataContext = dataContext;
    }

    public async Task CreateUserAsync(Users user)
    {
        using var db = _dataContext.CreateConnection();
        string sql = "Insert into Users( Username , Email , FullName , RegistrationDate ) values (@Username , @Email , @FullName , @RegistrationDate )";
        await db.ExecuteAsync(sql, user);
    }

    public async Task DeleteUserAsync(int id)
    {
        using var db = _dataContext.CreateConnection();
        string sql = "Delete from users where UserId = @id";
        await db.ExecuteAsync(sql, new { id });
    }

    public async Task<List<Users>> GetAllUsersAsync()
    {
        using var db = _dataContext.CreateConnection();
        string sql = "Select * from users";
        var users = await db.QueryAsync<Users>(sql);
        return users.ToList();
    }

    public async Task<Users> GetUserByIdAsync(int id)
    {
        using var db = _dataContext.CreateConnection();
        string sql = "Select * from users where UserId = @id ";
        var user = await db.QueryFirstOrDefaultAsync<Users>(sql, new { id });
        return user;
    }

    public async Task UpdateUserAsync(Users user)
    {
        using var db = _dataContext.CreateConnection();
        string sql = @"Update users set 
                        Username = @Username ,
                        Email = @Email , 
                        FullName = @FullName ,
                        RegistrationDate = @RegistrationDate 
                        where UserId = @UserId";
        await db.ExecuteAsync(sql, user);

    }
    public async Task<List<Users>> GetUsersSortedInDate()
    {
        using var db = _dataContext.CreateConnection();
        string sql = "Select * from users order by RegistrationDate";
        var sortedUsers = await db.QueryAsync<Users>(sql);
        return sortedUsers.ToList();
    }
}
