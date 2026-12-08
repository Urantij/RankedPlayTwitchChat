using System.Text.Json;
using Microsoft.Extensions.Logging;
using RankedPlayTwitchChat.Storage;
using RankedPlayTwitchChat.Storage.Models;
using RankedPlayTwitchChat.Tosu;
using RankedPlayTwitchChat.Twitge;
using RankedPlayTwitchChat.Utils;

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

        if (args.Contains("--download"))
        {
            int userId = int.Parse(args[args.IndexOf("--download") + 1]);

            var history = await DataPopulation.DownloadRankedPlayHistoryFullyAsync(
                "eyJ0eXAiOiJKV1QiLCJhbGciOiJSUzI1NiJ9.eyJhdWQiOiI0Nzg2MyIsImp0aSI6ImViYTY1NTk3NDI0NzFhYzBmMzRhNjJhYWI4YzA5MGM3MzRkMTkxMDVmM2Y0ZTIxY2QyZGJmODQ3MGM0NGQzNGVhZmM4YWVlNjQ5N2E1MzM0IiwiaWF0IjoxNzk2NzA1ODExLjM4NzM2OSwibmJmIjoxNzk2NzA1ODExLjM4NzM3MSwiZXhwIjoxNzk2NzkyMjExLjM4MjU4OCwic3ViIjoiNDc4NjMiLCJzY29wZXMiOlsicHVibGljIl19.lRyso5BU9dWUotwcrZ47vip-Ass-2VPsXaxiKnzSxY3XGFzxxgpWFl7XROSRTfH9_xIhK0A9x1jVJAVVhyO8Aib39lqWFR5mQ1oFsdT1lIAlJaYSwgnfYDtK6Kj5-ZTuR_vRWOcjq3y-mlufk8txXo90tdFDxoLZnJhVBphK8kza-9gEAU9jAVSYefPTzEeMESIQf6DHoU-wfnW-lyIxUEZVIyshTdGsjZuj-YEVNOpWFRuS42EQ4psoYcjijuH5R9VLhkwkcHkSJsDT7Z2GNAHiDFeTgiYDuDdw3il_GIzKceVmhnjD0i6v20-Ap4zc2GSRshqQKSkSmOd43EN0_yPL6THXZ54j6etD6UEKb7TI8ffcEdM1I0mVRgyfQeNAbscG7gxCRv9XISjGCcToSBDNfJEumaluvDylBZ8VzUq23DPn29djdaZV9cabRFfu_C_Kzjm5ZL7ZJEIfjPtrxIteZOltluiyfM_w6WEK3INWDlwzpudq49yl2E_3bElCRZYX1ObDN1t2ZoG-V8NdlwGsyqzFj9PknjgL4bAw5Uw9QC-Isz6P1Xq1zuWCSxPva4H9osKmeqpUh9u0m9ksf3xFCvTZdn-eA7S_2HXlrr_r_DYtpPgSvJd2M_DrkolgKPeE_iSkEnU7whQFfJCV4Wbj5g6naAXDagi93r2RQZk",
                userId, null);

            string data = JsonSerializer.Serialize(history);

            await File.WriteAllTextAsync("./historyfull.json", data);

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

        if (args.Contains("--process"))
        {
            await using (MyContext context = await database.CreateContextAsync())
            {
                await context.Database.EnsureDeletedAsync();
                await context.Database.EnsureCreatedAsync();
            }

            await DataPopulation.ProcessFullHistoryAsync("./historyfull.json", database);

            return;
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

        // DataToFileManager dataToFileManager = new(websocket, loggerFactory);
        // dataToFileManager.Start();

        await chat.StartAsync();

        Task websocketTask = Task.Run(async () =>
        {
            try
            {
                while (true)
                {
                    await websocket.DoLoopAsync([
                        "rankedPlay", "profile", "room", "leaderboard", "state",
                        // new TosuFilterObject("play", ["combo", "accuracy"]),
                        // new TosuFilterObject("menu", ["state", "bm"])
                    ]);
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

        // dataToFileManager.Dispose();
        
        await websocketTask;
    }
}