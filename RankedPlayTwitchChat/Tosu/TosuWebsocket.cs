using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;

namespace RankedPlayTwitchChat.Tosu;

[JsonSerializable(typeof(TosuWebsocketMessage))]
[JsonSerializable(typeof(TosuFilterObject[]))]
[JsonSerializable(typeof(string[]))]
partial class TosuJsonContext : JsonSerializerContext;

public class TosuWebsocket : IDisposable
{
    private readonly Uri _uri;
    private readonly ILogger _logger;
    private readonly JsonSerializerOptions _options;
    private ClientWebSocket _client;

    public event Action<TosuWebsocketMessage>? MessageReceived;

    public TosuWebsocket(Uri uri, ILoggerFactory loggerFactory)
    {
        _uri = uri;
        _logger = loggerFactory.CreateLogger<TosuWebsocket>();
        _client = new ClientWebSocket();

        _options = new JsonSerializerOptions()
        {
            TypeInfoResolver = TosuJsonContext.Default
        };
    }

    /// <summary>
    /// <inheritdoc cref="TosuWebsocket.DoLoopAsync(string[], CancellationToken)" />
    /// </summary>
    /// <param name="cancellationToken"></param>
    public Task DoLoopAsync(CancellationToken cancellationToken = default)
    {
        return DoLoopAsync([], cancellationToken);
    }

    /// <summary>
    /// Евейтит, пока не вылетит клиент, осторожно. Ну и ошибки кидает
    /// </summary>
    public async Task DoLoopAsync(object[] filters, CancellationToken cancellationToken = default)
    {
        if (_client.State != WebSocketState.None)
        {
            _client.Dispose();
            _client = new ClientWebSocket();
        }

        try
        {
            _logger.LogInformation("Коннектимся...");

            await _client.ConnectAsync(_uri, cancellationToken);

            if (filters.Length > 0)
            {
                await SendFiltersAsync(_client, filters, cancellationToken);
            }

            _logger.LogInformation("Пошло добро.");

            // рофл в том что без фильтров приходит гигантский пакет под милллиард мегабайт
            // а фильтры не всегда успевают сработать)
            // так что если мы ловим в первый пакет миллион мегабайт, флушим пока не кончиттся

            byte[] buffer = new byte[4096];
            int offset = 0;

            // 0 - инит
            // 1 - флушим
            // 2 - всё
            int skipState = 0;

            while (_client.State == WebSocketState.Open && !cancellationToken.IsCancellationRequested)
            {
                ArraySegment<byte> segment = new(buffer, offset, buffer.Length - offset);

                WebSocketReceiveResult receiveResult = await _client.ReceiveAsync(segment, cancellationToken);

                if (receiveResult.MessageType == WebSocketMessageType.Close)
                {
                    _logger.LogInformation("Сервер просит нас перестать.");
                    await _client.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "k", cancellationToken);
                    return;
                }

                offset += receiveResult.Count;

                if (!receiveResult.EndOfMessage)
                {
                    if (skipState == 1)
                    {
                        offset = 0;
                        continue;
                    }

                    if (offset >= buffer.Length)
                    {
                        if (skipState == 0)
                        {
                            offset = 0;
                            skipState = 1;
                            continue;
                        }

                        throw new Exception("Доктор буфер не вмещает столько байт.");
                    }

                    continue;
                }
                else if (skipState == 1)
                {
                    offset = 0;
                    skipState = 2;
                    continue;
                }

                skipState = 2;

                string content = Encoding.UTF8.GetString(buffer, 0, offset);

                TosuWebsocketMessage message = JsonSerializer.Deserialize<TosuWebsocketMessage>(content, _options);

                MessageReceived?.Invoke(message);

                offset = 0;
            }

            _logger.LogInformation("Всё, не читаем.");
        }
        finally
        {
            _client.Dispose();
        }
    }

    private static async Task SendFiltersAsync(ClientWebSocket client, object[] filters,
        CancellationToken cancellationToken)
    {
        string content =
            $"applyFilters:{JsonSerializer.Serialize(filters, filters.GetType(), TosuJsonContext.Default)}";

        byte[] message = Encoding.UTF8.GetBytes(content);

        await client.SendAsync(message, WebSocketMessageType.Text, true, cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }
}