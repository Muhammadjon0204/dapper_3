using System;
using Domain.Models;

namespace Infrastructure.Interface;

public interface IPostService
{

    Task CreatePostAsync(Posts post);
    Task<List<Posts>> GetAllPostsAsync();
    Task<Posts> GetPostByIdAsync(int id);
    Task UpdatePostAsync(Posts post);
    Task DeletePostAsync(int id);

}
