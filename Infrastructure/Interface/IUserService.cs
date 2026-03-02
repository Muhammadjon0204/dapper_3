using System;
using Domain.Models;

namespace Infrastructure.Interface;

public interface IUserService
{

    Task CreateUserAsync(Users user);
    Task<List<Users>> GetAllUsersAsync();
    Task<Users> GetUserByIdAsync(int id);
    Task UpdateUserAsync(Users user);
    Task DeleteUserAsync(int id);

}
