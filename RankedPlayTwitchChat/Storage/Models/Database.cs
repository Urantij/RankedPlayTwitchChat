using Microsoft.EntityFrameworkCore;

namespace RankedPlayTwitchChat.Storage.Models;

public class Database
{
    private readonly string _path;

    public Database(string path)
    {
        _path = path;
    }

    public async Task<MyContext> CreateContextAsync()
    {
        return new MyContext(_path);
    }

    public async Task UpdateWinAsync(MyContext context, long matchId, long userId, bool win)
    {
        MyRankedMatchPlayer player = new()
        {
            MatchId = matchId,
            UserId = userId
        };

        context.MatchPlayers.Attach(player);

        player.Win = win;

        await context.SaveChangesAsync();
    }

    public async Task<MyRankedUser> EnsureUserAsync(MyContext context, long userId, string name)
    {
        // по какой то очень смешной причине он считает квери ниже ДИНАМИК не смотря ни на что
        // MyRankedUser? user = await context.Users.FirstOrDefaultAsync(u => u.Id == id);
        // в других методах я юзаю поданный контекст. в экзамплах мсдн юзают поданный контект. но ТУТ
        // только новый контекст или иди нахуй)

        MyContext c = context;
        long id = userId;
        MyRankedUser? user = await c.Users.FirstOrDefaultAsync(u => u.Id == id);

        if (user != null)
            return user;

        user = new MyRankedUser()
        {
            Id = userId,
            Name = name
        };
        c.Users.Add(user);
        await c.SaveChangesAsync();

        return user;
    }
}