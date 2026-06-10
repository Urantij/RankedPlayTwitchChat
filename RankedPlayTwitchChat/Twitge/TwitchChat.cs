using Microsoft.Extensions.Logging;
using TwitchSimpleLib.Chat;

namespace RankedPlayTwitchChat.Twitge;

public class TwitchChat
{
    private readonly TwitchChatClient _chatClient;
    private readonly ChatAutoChannel _channel;
    private readonly ILogger _logger;

    public TwitchChat(string username, string token, string target, ILoggerFactory loggerFactory,
        CancellationToken cancellationToken = default)
    {
        _chatClient = new TwitchChatClient(true, new TwitchChatClientOpts(username, token), loggerFactory,
            cancellationToken);
        _chatClient.AuthFailed += AuthFailed;

        _channel = _chatClient.AddAutoJoinChannel(target);

        _logger = loggerFactory.CreateLogger<TwitchChat>();
    }

    public Task StartAsync()
    {
        return _chatClient.ConnectAsync();
    }

    public async Task SendTextAsync(string text)
    {
        await _channel.SendMessageAsync(text);
    }

    private void AuthFailed(object? sender, EventArgs e)
    {
        _logger.LogCritical("Ауф фейлед!");
    }
}