using System.Text;
using Microsoft.Extensions.Logging;
using RankedPlayTwitchChat.Tosu;

namespace RankedPlayTwitchChat.Work;

public class DataToFileManager : IDisposable
{
    private readonly string _accPath = "/tmp/osuacc.txt";
    private readonly string _comboPath = "/tmp/osucombo.txt";

    private readonly TosuWebsocket _websocket;
    private readonly ILogger<DataToFileManager> _logger;

    private FileStream? _accStream;
    private FileStream? _comboStream;

    private bool _isGameState = false;

    private double _lastAcc = 100;
    private int _lastCombo = 0;

    public DataToFileManager(TosuWebsocket websocket, ILoggerFactory loggerFactory)
    {
        _websocket = websocket;
        _logger = loggerFactory.CreateLogger<DataToFileManager>();
    }

    public void Start()
    {
        _accStream = File.Open(_accPath, FileMode.Create);
        _comboStream = File.Open(_comboPath, FileMode.Create);

        _websocket.MessageReceived += WebsocketOnMessageReceived;
    }

    private void WebsocketOnMessageReceived(TosuWebsocketMessage obj)
    {
        if (obj.State.Number != GameState.Play)
        {
            if (_isGameState)
            {
                _accStream?.Write([]);
                _accStream?.Flush();
                _comboStream?.Write([]);
                _comboStream?.Flush();

                _lastAcc = 100;
                _lastCombo = 0;

                _isGameState = false;
            }

            return;
        }

        _isGameState = true;

        if (obj.Play.Accuracy != _lastAcc)
        {
            _lastAcc = obj.Play.Accuracy;

            byte[] data = Encoding.ASCII.GetBytes($"{_lastAcc:F2}%");

            _accStream?.SetLength(0);
            _accStream?.Write(data);
            _accStream?.Flush();
        }

        if (obj.Play.Combo.Current != _lastCombo)
        {
            _lastCombo = obj.Play.Combo.Current;

            byte[] data = Encoding.ASCII.GetBytes($"{_lastCombo}x");

            _comboStream?.SetLength(0);
            _comboStream?.Write(data);
            _comboStream?.Flush();
        }
    }

    public void Dispose()
    {
        _accStream?.Dispose();
        _comboStream?.Dispose();
    }
}