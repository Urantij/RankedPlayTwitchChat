using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RankedPlayTwitchChat.Storage.Models;
using RankedPlayTwitchChat.Tosu;
using RankedPlayTwitchChat.Twitge;
using RankedPlayTwitchChat.Utils;

namespace RankedPlayTwitchChat;

class GameData
{
    public long RoomId { get; }
    public long EnemyId { get; }
    public long? WinnerId { get; set; }

    public GameData(long roomId, long enemyId)
    {
        RoomId = roomId;
        EnemyId = enemyId;
    }
}

public class Worker
{
    private readonly TwitchChat _chat;
    private readonly TosuWebsocket _websocket;
    private readonly Database _database;
    private readonly ILogger<Worker> _logger;

    private GameData? _gameData;

    public Worker(TwitchChat chat, TosuWebsocket websocket, Database database, ILoggerFactory loggerFactory)
    {
        _chat = chat;
        _websocket = websocket;
        _database = database;
        _logger = loggerFactory.CreateLogger<Worker>();
    }

    public void Start()
    {
        _websocket.MessageReceived += WebsocketOnMessageReceived;
    }

    private void WebsocketOnMessageReceived(TosuWebsocketMessage obj)
    {
        if (obj.RankedPlay == null)
        {
            _gameData = null;
            return;
        }

        if (obj.Room == null)
            return;

        RankedPlayUserData me = obj.RankedPlay.Users.First(u => u.Id == obj.Profile.Id);
        RankedPlayUserData? them = obj.RankedPlay.Users.FirstOrDefault(u => u != me);

        if (_gameData != null && _gameData.RoomId == obj.Room.RoomId)
        {
            if (_gameData.WinnerId != null || obj.RankedPlay.WinningUserId == null)
                return;

            _gameData.WinnerId = obj.RankedPlay.WinningUserId;

            _logger.LogInformation("Нашли победителя!");

            GameData gameData = _gameData;

            Task.Run(async () =>
            {
                try
                {
                    await using var context = await _database.CreateContextAsync();

                    await _database.UpdateWinAsync(context, obj.Room.RoomId, me.Id,
                        obj.RankedPlay.WinningUserId == me.Id);
                    await _database.UpdateWinAsync(context, obj.Room.RoomId, gameData.EnemyId,
                        obj.RankedPlay.WinningUserId == gameData.EnemyId);

                    await context.SaveChangesAsync();
                }
                catch (Exception e)
                {
                    _logger.LogError(e, "ааааа ммм1");
                }
            });
            return;
        }

        // значит новая рума
        {
            if (them == null)
            {
                return;
            }

            Room.User meRoom = obj.Room.Users.First(u => u.Id == me.Id);
            // если ливнул его уже не будет тут.
            Room.User? themRoom = obj.Room.Users.FirstOrDefault(u => u != meRoom);

            if (meRoom.Info == null || themRoom?.Info == null)
                return;

            GameData gameData = _gameData = new GameData(obj.Room.RoomId, themRoom.Id);

            Task.Run(async () =>
            {
                try
                {
                    await using var context = await _database.CreateContextAsync();

                    // прекомайл приколы
                    long roomId = obj.Room.RoomId;
                    MyRankedMatch? existingMatch =
                        await context.Matches.FirstOrDefaultAsync(m => m.Id == roomId);
                    if (existingMatch != null)
                    {
                        _logger.LogInformation("Был найден уже существующий матч");
                        return;
                    }

                    // прекомайл приколы
                    long meId = me.Id;
                    long enemyId = gameData.EnemyId;
                    MyRankedMatch[] commonMatches = await context.Matches.Where(common =>
                            common.Players.Any(p => p.UserId == meId) &&
                            common.Players.Any(p => p.UserId == enemyId))
                        .Include(m => m.Players)
                        .ToArrayAsync();

                    MyRankedUser meDb = await _database.EnsureUserAsync(context, me.Id, meRoom.Info.Username);
                    MyRankedUser themDb =
                        await _database.EnsureUserAsync(context, gameData.EnemyId, themRoom.Info.Username);

                    MyRankedMatch match = new()
                    {
                        Id = obj.Room.RoomId,
                        Date = DateTimeOffset.UtcNow,
                        Users = [meDb, themDb]
                    };
                    context.Matches.Add(match);
                    await context.SaveChangesAsync();

                    _logger.LogInformation("Добавили новый матч");

                    string flag = Symbols.FindFlag(themRoom.Info.Country) ?? "?";

                    string statString;
                    if (commonMatches.Length == 0)
                    {
                        statString = "Мы раньше не виделись.";
                    }
                    else
                    {
                        int wins = 0;
                        int loses = 0;
                        foreach (MyRankedMatch myRankedMatch in commonMatches)
                        {
                            if (myRankedMatch.Players.First(p => p.UserId == me.Id).Win == true)
                            {
                                wins++;
                            }
                            else if (myRankedMatch.Players.First(p => p.UserId == gameData.EnemyId).Win == true)
                            {
                                loses++;
                            }
                        }

                        statString = $"{wins}:{loses}";
                    }

                    await _chat.SendTextAsync(
                        $"Новый матч! {obj.RankedPlay.StarRating:F3}* Играешь против {themRoom.Info.Username} {flag} ({them.Info.Rating}) {statString}");
                }
                catch (Exception e)
                {
                    _logger.LogError(e, "ааааа ммм2");
                }
            });
        }
    }
}