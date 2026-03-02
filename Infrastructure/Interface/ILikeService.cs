using System;
using Domain.Models;

namespace Infrastructure.Interface;

public interface ILikeService
{

    Task CreateLikeForPostAsync(Likes likes);
    Task<int> GetLikesFromPost(int postId);
    Task<int> DeleteLikesFromPost(int postId);

}
