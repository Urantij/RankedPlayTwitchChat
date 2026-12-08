using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using RankedPlayTwitchChat.Storage;
using RankedPlayTwitchChat.Storage.Models;

namespace RankedPlayTwitchChat.Utils;

public static class DataPopulation
{
    private static long myId = 9997982;

    // я открыл страницу ранкед плея, полностью её пролистал, скачал хтмл и регексом достал ссылки на все комнаты.
    private static readonly long[] HardcodedRooms =
    [
        3207365, 3207025, 3203921, 3203709, 3203674, 3203549, 3190548,
        3190364, 3190242, 3189692, 3188251, 3188097, 3187896, 3187785,
        3187682, 3187569, 3186869, 3186740,
        3161337, 3161283, 3161252, 3161135, 3161054, 3160940, 3160808, 3160709, 3160647, 3160027, 3159929, 3159755,
        3159702, 3148444, 3148351, 3148281, 3148231, 3148148, 3148067, 3147990, 3146435, 3146328, 3146238, 3141033,
        3140565, 3137921, 3117137, 3115525, 3108249, 3107694, 3107356, 3106838, 3105150, 3104723, 3104612, 3104507,
        3104388, 3104318, 3104081, 3089792, 3079094, 2975747, 2975636, 2975497, 2975350, 2975248, 2975192, 2974960,
        2974844, 2962232, 2961998, 2961892, 2961601, 2961687, 2961538, 2961489, 2961241, 2961152, 2961054, 2961001,
        2960945, 2960810, 2950761, 2946418, 2946314, 2946133, 2946008, 2945906, 2945832, 2932454, 2932236, 2931968,
        2931701, 2931433, 2931239, 2931001, 2928418, 2928314, 2928241, 2928123, 2915782, 2915647, 2915484, 2905750,
        2902610, 2902468, 2902353, 2902220, 2890809, 2890434, 2890080, 2889112, 2864625, 2864505, 2864283, 2864223,
        2864152, 2863682, 2818907, 2818490, 2818354, 2818035, 2817657, 2817564, 2785022, 2784918, 2784753, 2784348,
        2784155, 2783907, 2783789, 2781887, 2781807, 2781695, 2781608, 2772924, 2764479, 2764394, 2764279, 2763937,
        2763499, 2756203, 2755707, 2755380, 2754547, 2753587, 2752945, 2752099, 2752001, 2743504, 2743317, 2743215,
        2742698, 2742138, 2741105, 2740693, 2740648, 2740496, 2740288, 2730740, 2730301, 2727626, 2726917, 2726706,
        2726616, 2726430, 2556994, 2556668, 2554292, 2554009, 2553829, 2553779, 2553027, 2552879, 2552712, 2536088,
        2535470, 2534917, 2533374, 2533145, 2532654, 2531951, 2530931, 2530618, 2530287, 2528694, 2505039, 2504338,
        2503806, 2503296, 2502832, 2502740, 2502629,
    ];

    public static async Task AddAsync(string token, long[] rooms, Database database)
    {
        long myId = 9997982;

        rooms = rooms.Order().ToArray();

        using HttpClient client = new();

        await using var context = await database.CreateContextAsync();

        foreach (long roomId in rooms)
        {
            (MyRankedMatch match, MyContext context)?
                pair = await LoadMatchAsync(client, database, myId, token, roomId);
            if (pair == null)
                continue;

            pair.Value.context.Matches.Add(pair.Value.match);
            await pair.Value.context.SaveChangesAsync();

            await pair.Value.context.DisposeAsync();

            Console.WriteLine($"added {roomId}");
        }
    }

    public static async Task<List<JsonObject>> DownloadRankedPlayHistoryAsync(int id, int? lastKnownRoomId)
    {
        using HttpClient client = new();

        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        string? cursorString = null;

        List<JsonObject> result = [];

        do
        {
            var queryParams = new Dictionary<string, string?>
            {
                ["is_active"] = "0",
            };

            if (cursorString != null)
            {
                await Task.Delay(TimeSpan.FromSeconds(10));

                queryParams["cursor_string"] = cursorString;
            }

            using var content = new FormUrlEncodedContent(queryParams);
            string queryString = await content.ReadAsStringAsync();

            using HttpRequestMessage requestMessage =
                new(HttpMethod.Get, $"https://osu.ppy.sh/users/{id}/ranked-play?{queryString}");

            Console.WriteLine("Кидаем запрос...");

            HttpResponseMessage responseMessage =
                await client.SendAsync(requestMessage, HttpCompletionOption.ResponseContentRead);

            responseMessage.EnsureSuccessStatusCode();

            JsonObject responseObject = await responseMessage.Content.ReadFromJsonAsync<JsonObject>();

            cursorString = responseObject?["cursor_string"]?.GetValue<string>();

            if (cursorString == null)
            {
                Console.WriteLine("курсор пропал");
            }

            JsonArray? roomsArray = responseObject?["rooms"]?.AsArray();

            if (roomsArray == null || roomsArray.Count == 0)
            {
                Console.WriteLine("румы пропали");
                cursorString = null;
                break;
            }

            int added = 0;
            foreach (JsonNode roomNode in roomsArray)
            {
                long roomId = roomNode["id"].GetValue<long>();

                if (roomId == lastKnownRoomId)
                {
                    Console.WriteLine("нашли уже известную руму");
                    cursorString = null;
                    break;
                }

                result.Add(roomNode.AsObject());
                added++;
            }

            // RoomModel[] rooms = roomsArray.Deserialize<RoomModel[]>();
            // foreach (RoomModel room in rooms)
            // {
            //     if (room.Id == lastKnownRoomId)
            //     {
            //         Console.WriteLine("нашли уже известную руму");
            //         cursorString = null;
            //         break;
            //     }
            //
            //     result.Add(room);
            //     added++;
            // }

            Console.WriteLine($"добавили {added} комнат");
        } while (cursorString != null);

        return result;
    }

    public static async Task<List<JsonObject>> DownloadRankedPlayHistoryFullyAsync(string token, int id,
        int? lastKnownRoomId)
    {
        using HttpClient client = new();

        using HttpClient secondClient = new();

        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        string? cursorString = null;

        List<JsonObject> result = [];

        do
        {
            var queryParams = new Dictionary<string, string?>
            {
                ["is_active"] = "0",
            };

            if (cursorString != null)
            {
                await Task.Delay(TimeSpan.FromSeconds(10));

                queryParams["cursor_string"] = cursorString;
            }

            using var content = new FormUrlEncodedContent(queryParams);
            string queryString = await content.ReadAsStringAsync();

            using HttpRequestMessage requestMessage =
                new(HttpMethod.Get, $"https://osu.ppy.sh/users/{id}/ranked-play?{queryString}");

            Console.WriteLine("Кидаем запрос...");

            HttpResponseMessage responseMessage =
                await client.SendAsync(requestMessage, HttpCompletionOption.ResponseContentRead);

            responseMessage.EnsureSuccessStatusCode();

            JsonObject responseObject = await responseMessage.Content.ReadFromJsonAsync<JsonObject>();

            cursorString = responseObject?["cursor_string"]?.GetValue<string>();

            if (cursorString == null)
            {
                Console.WriteLine("курсор пропал");
            }

            JsonArray? roomsArray = responseObject?["rooms"]?.AsArray();

            if (roomsArray == null || roomsArray.Count == 0)
            {
                Console.WriteLine("румы пропали");
                cursorString = null;
                break;
            }

            int added = 0;
            foreach (JsonNode roomNode in roomsArray)
            {
                long roomId = roomNode["id"].GetValue<long>();

                if (roomId == lastKnownRoomId)
                {
                    Console.WriteLine("нашли уже известную руму");
                    cursorString = null;
                    break;
                }

                var a = await Ggg(roomId, client, token);

                JsonObject obj = new JsonObject();

                obj["1"] = roomNode.DeepClone();
                obj["2"] = a.roomNode.DeepClone();
                obj["3"] = a.leaderboardRoom.DeepClone();

                result.Add(obj);
                added++;
            }

            Console.WriteLine($"добавили {added} комнат");
        } while (cursorString != null);

        return result;
    }

    static async Task<(JsonNode roomNode, JsonNode leaderboardRoom)> Ggg(long roomId, HttpClient client, string token)
    {
        JsonNode firstNode;
        {
            await Task.Delay(TimeSpan.FromSeconds(1));
            using HttpRequestMessage requestMessage =
                new(HttpMethod.Get, $"https://osu.ppy.sh/api/v2/rooms/{roomId}");
            requestMessage.Headers.Accept.Add(MediaTypeWithQualityHeaderValue.Parse("application/json"));
            requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using HttpResponseMessage responseMessage =
                await client.SendAsync(requestMessage, HttpCompletionOption.ResponseContentRead);

            string responseString = await responseMessage.Content.ReadAsStringAsync();
            firstNode = JsonNode.Parse(responseString);
        }

        JsonNode secondNode;
        {
            await Task.Delay(TimeSpan.FromSeconds(1));
            using HttpRequestMessage requestMessage =
                new(HttpMethod.Get, $"https://osu.ppy.sh/api/v2/rooms/{roomId}/leaderboard");
            requestMessage.Headers.Accept.Add(MediaTypeWithQualityHeaderValue.Parse("application/json"));
            requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using HttpResponseMessage responseMessage =
                await client.SendAsync(requestMessage, HttpCompletionOption.ResponseContentRead);

            string responseString = await responseMessage.Content.ReadAsStringAsync();
            secondNode = JsonNode.Parse(responseString);
        }

        return (firstNode, secondNode);
    }

    public static async Task ProcessFullHistoryAsync(string filePath, Database database)
    {
        await using FileStream fs = new(filePath, FileMode.Open);

        IAsyncEnumerable<JsonObject> objs = JsonSerializer.DeserializeAsyncEnumerable<JsonObject>(fs);

        await foreach (JsonObject obj in objs)
        {
            long roomId = obj["1"]["id"].GetValue<long>();

            var firstNode = obj["2"].AsObject();
            var secondNode = obj["3"].AsObject();

            JsonArray playlist = firstNode["playlist"].AsArray();

            if (playlist.Count == 0)
            {
                Console.WriteLine($"{roomId} no items");
                continue;
            }

            int ruleset = playlist[0]["ruleset_id"].GetValue<int>();
            if (ruleset != 0)
            {
                Console.WriteLine($"не стд {roomId}");
                continue;
            }

            JsonArray leaderboard = secondNode["leaderboard"].AsArray();
            if (leaderboard.Count != 2)
            {
                Console.WriteLine($"че матч? {roomId}");
                continue;
            }

            JsonNode winner = leaderboard[0];
            JsonNode loser = leaderboard[1];

            long winnerId = winner["user_id"].GetValue<long>();
            string winnerName = winner["user"]["username"].GetValue<string>();
            long loserId = loser["user_id"].GetValue<long>();
            string loserName = loser["user"]["username"].GetValue<string>();

            if (winnerId == myId)
            {
                Console.WriteLine($"мы победии! {roomId}");
            }
            else
            {
                Console.WriteLine($"ми проиграли.. {roomId}");
            }

            DateTimeOffset date = DateTimeOffset.Parse(firstNode["starts_at"].GetValue<string>());

            MyContext context = await database.CreateContextAsync();

            MyRankedUser winDb = await database.EnsureUserAsync(context, winnerId, winnerName);
            MyRankedUser loseDb = await database.EnsureUserAsync(context, loserId, loserName);

            MyRankedMatch match = new()
            {
                Date = date,
                Id = roomId,
                Players =
                [
                    new MyRankedMatchPlayer()
                    {
                        MatchId = roomId,
                        UserId = winnerId,
                        Win = true
                    },
                    new MyRankedMatchPlayer()
                    {
                        MatchId = roomId,
                        UserId = loserId,
                        Win = false
                    }
                ]
            };

            context.Matches.Add(match);

            await context.SaveChangesAsync();
        }
    }

    public static async Task DoAsync(string token, long[] additionalRooms, Database database)
    {
        long myId = 9997982;

        using HttpClient client = new();

        long[] rooms = HardcodedRooms.Concat(additionalRooms).Distinct().Order().ToArray();

        int skip = 0;
        {
            await using var context = await database.CreateContextAsync();
            MyRankedMatch? latestMatch = await context.Matches.OrderByDescending(m => m.Id).FirstOrDefaultAsync();

            if (latestMatch != null)
            {
                int index = rooms.IndexOf(latestMatch.Id);

                if (index == rooms.Length - 1)
                {
                    Console.WriteLine($"последний матч есть. {latestMatch.Id}");
                    return;
                }

                if (index == -1)
                {
                    Console.WriteLine("такова мы ещё не видели даже");
                    return;
                }

                skip = index + 1;
            }

            Console.WriteLine($"делаем {rooms.Length - skip}");
        }

        foreach (long roomId in rooms.Skip(skip))
        {
            (MyRankedMatch match, MyContext context)?
                pair = await LoadMatchAsync(client, database, myId, token, roomId);
            if (pair == null)
                continue;

            pair.Value.context.Matches.Add(pair.Value.match);
            await pair.Value.context.SaveChangesAsync();

            await pair.Value.context.DisposeAsync();
        }
    }

    private static async Task<(MyRankedMatch match, MyContext context)?> LoadMatchAsync(HttpClient client,
        Database database, long myId,
        string token,
        long roomId)
    {
        JsonNode firstNode;
        {
            await Task.Delay(TimeSpan.FromSeconds(1));
            using HttpRequestMessage requestMessage =
                new(HttpMethod.Get, $"https://osu.ppy.sh/api/v2/rooms/{roomId}");
            requestMessage.Headers.Accept.Add(MediaTypeWithQualityHeaderValue.Parse("application/json"));
            requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using HttpResponseMessage responseMessage =
                await client.SendAsync(requestMessage, HttpCompletionOption.ResponseContentRead);

            string responseString = await responseMessage.Content.ReadAsStringAsync();
            firstNode = JsonNode.Parse(responseString);
        }

        JsonArray playlist = firstNode["playlist"].AsArray();

        if (playlist.Count == 0)
        {
            Console.WriteLine($"{roomId} no items");
            return null;
        }

        int ruleset = playlist[0]["ruleset_id"].GetValue<int>();
        if (ruleset != 0)
        {
            Console.WriteLine($"не стд {roomId}");
            return null;
        }

        JsonNode secondNode;
        {
            await Task.Delay(TimeSpan.FromSeconds(1));
            using HttpRequestMessage requestMessage =
                new(HttpMethod.Get, $"https://osu.ppy.sh/api/v2/rooms/{roomId}/leaderboard");
            requestMessage.Headers.Accept.Add(MediaTypeWithQualityHeaderValue.Parse("application/json"));
            requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using HttpResponseMessage responseMessage =
                await client.SendAsync(requestMessage, HttpCompletionOption.ResponseContentRead);

            string responseString = await responseMessage.Content.ReadAsStringAsync();
            secondNode = JsonNode.Parse(responseString);
        }

        // https://osu.ppy.sh/multiplayer/rooms/2553779
        // оказывается партисипантом может быть 1)

        // а ещё нельзя отличить дуели от норм ранкеда)

        JsonArray leaderboard = secondNode["leaderboard"].AsArray();
        if (leaderboard.Count != 2)
        {
            Console.WriteLine($"че матч? {roomId}");
            return null;
        }

        JsonNode winner = leaderboard[0];
        JsonNode loser = leaderboard[1];

        long winnerId = winner["user_id"].GetValue<long>();
        string winnerName = winner["user"]["username"].GetValue<string>();
        long loserId = loser["user_id"].GetValue<long>();
        string loserName = loser["user"]["username"].GetValue<string>();

        if (winnerId == myId)
        {
            Console.WriteLine($"мы победии! {roomId}");
        }
        else
        {
            Console.WriteLine($"ми проиграли.. {roomId}");
        }

        DateTimeOffset date = DateTimeOffset.Parse(firstNode["starts_at"].GetValue<string>());

        MyContext context = await database.CreateContextAsync();

        MyRankedUser winDb = await database.EnsureUserAsync(context, winnerId, winnerName);
        MyRankedUser loseDb = await database.EnsureUserAsync(context, loserId, loserName);

        MyRankedMatch match = new()
        {
            Date = date,
            Id = roomId,
            Players =
            [
                new MyRankedMatchPlayer()
                {
                    MatchId = roomId,
                    UserId = winnerId,
                    Win = true
                },
                new MyRankedMatchPlayer()
                {
                    MatchId = roomId,
                    UserId = loserId,
                    Win = false
                }
            ]
        };

        return (match, context);
    }
}