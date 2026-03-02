
using Domain.Models;
using Infrastructure.Context;
using Infrastructure.Service;


var dataContext = new DataContext();
CommentService commentService = new CommentService(dataContext);
LikeService likeService = new LikeService(dataContext);
PostService postService = new PostService(dataContext);
UserService userService = new UserService(dataContext);
LikesFromPost likesFromPost = new LikesFromPost(dataContext);
PostStatisticsService postStatisticsService = new PostStatisticsService(dataContext);
UserPostLikeStatisticService userPostLikeStatisticService = new UserPostLikeStatisticService(dataContext);
CommentUserStatistic commentUserStatistic = new CommentUserStatistic(dataContext);

while (true)
{

    System.Console.WriteLine();
    Console.Clear();
    Console.WriteLine("=============== Instagramm Service ===============");
    Console.WriteLine("1.  Все пользователи");
    Console.WriteLine("2.  Найти пользователя по ID");
    Console.WriteLine("3.  Добавить пользователя");
    Console.WriteLine("4.  Удалить пользователя");
    Console.WriteLine("5.  Все посты");
    Console.WriteLine("6.  Найти пост по ID");
    Console.WriteLine("7.  Добавить пост");
    Console.WriteLine("8.  Удалить пост");
    Console.WriteLine("9.  Лайков на посте");
    Console.WriteLine("10. Поставить лайк");
    Console.WriteLine("11. Удалить лайк");
    Console.WriteLine("12. Комментарии поста");
    Console.WriteLine("13. Добавить комментарий");
    Console.WriteLine("14. Удалить комментарий");
    Console.WriteLine("15. Топ-5 постов");
    Console.WriteLine("16. Посты с комментариями > 3");
    Console.WriteLine("0.  Выход");
    Console.Write("\nВыбор: ");

    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":
            var users = await userService.GetAllUsersAsync();
            Console.WriteLine("Все пользователи:");
            foreach (var user in users)
            {
                Console.WriteLine($"  Имя:      {user.FullName}");
                Console.WriteLine($"  Логин:    {user.Username}");
                Console.WriteLine($"  Email:    {user.Email}");
                Console.WriteLine($"  Дата регистрации: {user.RegistrationDate:dd.MM.yyyy}");
                Console.WriteLine("  ──────────────────────────────────────────────────────");
            }
            break;
        case "2":
            System.Console.Write("Введите ID пользователя: ");
            int userId = int.Parse(Console.ReadLine() ?? "");
            var Oneuser = await userService.GetUserByIdAsync(userId);
            System.Console.WriteLine();
            if (Oneuser != null)
            {
                Console.Write($"Пользователь с ID {userId} : ");
                System.Console.WriteLine($"Логин: {Oneuser.Username}");
                Console.WriteLine($"Полное имя: {Oneuser.FullName} ");
                Console.WriteLine($"Email: {Oneuser.Email}");
                Console.WriteLine($"Дата регистрации: {Oneuser.RegistrationDate}");
                System.Console.WriteLine("──────────────────────────────────────────────────────");
            }
            else
            {
                Console.WriteLine("Пользователь не найден.");
            }
            break;
        case "3":
            Console.Write("Username: ");
            string username = Console.ReadLine() ?? "";
            Console.Write("Email: ");
            string email = Console.ReadLine() ?? "";
            Console.Write("FullName: ");
            string fullName = Console.ReadLine() ?? "";
            await userService.CreateUserAsync(new Users
            {
                Username = username,
                Email = email,
                FullName = fullName,
                RegistrationDate = DateTime.Today
            });
            Console.WriteLine("Пользователь добавлен!");
            break;

        case "4":
            Console.Write("Введите ID пользователя: ");
            int deleteUserId = int.Parse(Console.ReadLine() ?? "0");
            await userService.DeleteUserAsync(deleteUserId);
            Console.WriteLine("Пользователь удалён!");
            break;

        case "5":
            Console.WriteLine("\n--- ВСЕ ПОСТЫ ---");
            var posts = await postService.GetAllPostsAsync();
            foreach (var p in posts)
                Console.WriteLine($"[{p.PostId}] {p.Content} | Лайков: {p.LikeCount}");
            break;

        case "6":
            Console.Write("Введите ID поста: ");
            int postId = int.Parse(Console.ReadLine() ?? "0");
            var post = await postService.GetPostByIdAsync(postId);
            if (post == null)
                Console.WriteLine("Пост не найден!");
            else
                Console.WriteLine($"[{post.PostId}] {post.Content} | Лайков: {post.LikeCount}");
            break;

        case "7":
            Console.Write("UserId: ");
            int newUserId = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Текст поста: ");
            string content = Console.ReadLine() ?? "";
            await postService.CreatePostAsync(new Posts
            {
                UserId = newUserId,
                Content = content,
                CreationDate = DateTime.Today,
                LikeCount = 0
            });
            Console.WriteLine("Пост добавлен!");
            break;

        case "8":
            Console.Write("Введите ID поста: ");
            int deletePostId = int.Parse(Console.ReadLine() ?? "0");
            await postService.DeletePostAsync(deletePostId);
            Console.WriteLine("Пост удалён!");
            break;

        case "9":
            Console.Write("Введите ID поста: ");
            int likesPostId = int.Parse(Console.ReadLine() ?? "0");
            int likesCount = await likeService.GetLikesFromPost(likesPostId);
            Console.WriteLine($"Лайков на посте: {likesCount}");
            break;

        case "10":
            Console.Write("Ваш UserId: ");
            int likeUserId = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("PostId: ");
            int likePostId = int.Parse(Console.ReadLine() ?? "0");
            await likeService.CreateLikeForPostAsync(new Likes
            {
                UserId = likeUserId,
                PostId = likePostId,
                LikeDate = DateTime.Today
            });
            Console.WriteLine("Лайк поставлен!");
            break;

        case "11":
            Console.Write("Введите ID поста для удаления лайков: ");
            int deleteLikePostId = int.Parse(Console.ReadLine() ?? "0");
            int deleted = await likeService.DeleteLikesFromPost(deleteLikePostId);
            Console.WriteLine($"Удалено лайков: {deleted}");
            break;

        case "12":
            Console.Write("Введите ID поста: ");
            int commentsPostId = int.Parse(Console.ReadLine() ?? "0");
            var comments = await commentUserStatistic.GetAllCommentsFromPostAsync(commentsPostId);
            foreach (var c in comments)
                Console.WriteLine(c);
            break;

        case "13":
            Console.Write("Ваш UserId: ");
            int commentUserId = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("PostId: ");
            int commentPostId = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Комментарий: ");
            string commentText = Console.ReadLine() ?? "";
            await commentService.CreateCommentForPostAsync(commentUserId, commentPostId, commentText);
            Console.WriteLine("Комментарий добавлен!");
            break;

        case "14":
            Console.Write("Введите ID комментария: ");
            int deleteCommentId = int.Parse(Console.ReadLine() ?? "0");
            await commentService.DeleteCommentFromPostAsync(deleteCommentId);
            Console.WriteLine("Комментарий удалён!");
            break;

        case "15":
            Console.WriteLine("\n--- ТОП-5 ПОСТОВ ---");
            var top5 = await postStatisticsService.GetTop5PostsAsync();
            int rank = 1;
            foreach (var p in top5)
                Console.WriteLine($"{rank++}. {p.Content} | Лайков: {p.LikesCount} | Комментариев: {p.CommentsCount}");
            break;

        case "16":
            Console.WriteLine("\n--- ПОСТЫ С КОММЕНТАРИЯМИ > 3 ---");
            var activePosts = await postStatisticsService.GetPostsWithMoreThan3CommentsAsync();
            foreach (var p in activePosts)
                Console.WriteLine($"{p.Content} | Лайков: {p.LikesCount} | Комментариев: {p.CommentsCount}");
            break;

        case "0":
            Console.WriteLine("До свидания!");
            return;

        default:
            Console.WriteLine("Неверный выбор!");
            break;

    }
    Console.WriteLine("\nНажмите любую клавишу...");
    Console.ReadKey();


}