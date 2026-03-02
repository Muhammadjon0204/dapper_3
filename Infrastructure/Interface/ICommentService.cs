using System;
using Domain.Models;

namespace Infrastructure.Interface;

public interface ICommentService
{

    Task CreateCommentForPostAsync(int userId, int postId, string comment);
    Task DeleteCommentFromPostAsync(int CommentId);

}
