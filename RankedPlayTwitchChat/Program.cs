using Microsoft.Extensions.Logging;
using RankedPlayTwitchChat.Storage;
using RankedPlayTwitchChat.Storage.Models;
using RankedPlayTwitchChat.Tosu;
using RankedPlayTwitchChat.Twitge;

namespace RankedPlayTwitchChat;

class Program
{
    static async Task Main(string[] args)
    {
        // ~/.dotnet/tools/dotnet-ef dbcontext optimize --output-dir ./Storage/Compiled --precompile-queries --nativeaot
        Console.WriteLine("Hello, World!");

        if (args.Contains("--help"))
        {
            Console.WriteLine("--populate (--add) --announce");
            return;
        }

        ILoggerFactory loggerFactory =
            LoggerFactory.Create(bco =>
            {
                bco.AddSimpleConsole(cco => { cco.TimestampFormat = "[HH:mm:ss] "; });
                // bco.SetMinimumLevel(LogLevel.Debug);
            });

        Database database = new("./data.sqlite");

        await using (MyContext context = await database.CreateContextAsync())
        {
            // да в аот смерть. мне всё равно
            await context.Database.EnsureCreatedAsync();
        }

        if (args.Contains("--populate"))
        {
            if (!File.Exists("./osutoken"))
            {
                Console.WriteLine("./osutoken");
                return;
            }

            string osuToken = (await File.ReadAllLinesAsync("./osutoken"))[0];

            if (args.Contains("--add"))
            {
                if (!File.Exists("./add"))
                {
                    Console.WriteLine("./add");
                    return;
                }

                long[] addRooms = (await File.ReadAllTextAsync("./add"))
                    .Split([',', ' '], StringSplitOptions.RemoveEmptyEntries)
                    .Select(long.Parse)
                    .ToArray();
                Console.WriteLine($"{addRooms.Length} rooms");

                await Utils.DataPopulation.AddAsync(
                    osuToken,
                    addRooms,
                    database);
            }
            else
            {
                long[] additionalRooms;
                if (File.Exists("./rooms"))
                {
                    additionalRooms = (await File.ReadAllTextAsync("./rooms"))
                        .Split([',', ' '], StringSplitOptions.RemoveEmptyEntries)
                        .Select(long.Parse)
                        .ToArray();
                    Console.WriteLine($"{additionalRooms.Length} rooms");
                }
                else additionalRooms = [];

                await Utils.DataPopulation.DoAsync(
                    osuToken,
                    additionalRooms,
                    database);
            }

            return;
        }

        ILogger logger = loggerFactory.CreateLogger("Main");

        string configPath = args.FirstOrDefault() ?? "./config";

        string[] config = await File.ReadAllLinesAsync(configPath);
        Uri uri = new(config[0]);
        string username = config[1];
        string token = config[2];
        string target = config[3];

        logger.LogInformation("Летим в {uri}", uri);

        TwitchChat chat = new(username, token, target, loggerFactory);
        TosuWebsocket websocket = new TosuWebsocket(uri, loggerFactory);

        Worker worker = new(chat, websocket, database, loggerFactory);

        worker.Start();

        await chat.StartAsync();

        Task websocketTask = Task.Run(async () =>
        {
            try
            {
                while (true)
                {
                    await websocket.DoLoopAsync(["rankedPlay", "profile", "room", "leaderboard"]);
                    // await websocket.DoLoopAsync();

                    logger.LogInformation("а вебсокет здох, перезапустим...");
                    await Task.Delay(TimeSpan.FromSeconds(5));
                }
            }
            catch (Exception e)
            {
                logger.LogError(e, "вебсокет сосал");
            }
        });

        if (args.Contains("--announce"))
        {
            await chat.SendTextAsync("я живой");
        }

        while (true)
        {
            Console.WriteLine("де уж");
            string? read = Console.ReadLine();

            if (read == null)
                break;
        }

        await websocketTask;
    }
}