using System.Text.Json.Serialization;

namespace RankedPlayTwitchChat.Tosu;

public enum CountryCode
{
    Oc = 1,
    Eu = 2,
    Ad = 3,
    Ae = 4,
    Af = 5,
    Ag = 6,
    Ai = 7,
    Al = 8,
    Am = 9,
    An = 10,
    Ao = 11,
    Aq = 12,
    Ar = 13,
    As = 14,
    At = 15,
    Au = 16,
    Aw = 17,
    Az = 18,
    Ba = 19,
    Bb = 20,
    Bd = 21,
    Be = 22,
    Bf = 23,
    Bg = 24,
    Bh = 25,
    Bi = 26,
    Bj = 27,
    Bm = 28,
    Bn = 29,
    Bo = 30,
    Br = 31,
    Bs = 32,
    Bt = 33,
    Bv = 34,
    Bw = 35,
    By = 36,
    Bz = 37,
    Ca = 38,
    Cc = 39,
    Cd = 40,
    Cf = 41,
    Cg = 42,
    Ch = 43,
    Ci = 44,
    Ck = 45,
    Cl = 46,
    Cm = 47,
    Cn = 48,
    Co = 49,
    Cr = 50,
    Cu = 51,
    Cv = 52,
    Cx = 53,
    Cy = 54,
    Cz = 55,
    De = 56,
    Dj = 57,
    Dk = 58,
    Dm = 59,
    Do = 60,
    Dz = 61,
    Ec = 62,
    Ee = 63,
    Eg = 64,
    Eh = 65,
    Er = 66,
    Es = 67,
    Et = 68,
    Fi = 69,
    Fj = 70,
    Fk = 71,
    Fm = 72,
    Fo = 73,
    Fr = 74,
    Fx = 75,
    Ga = 76,
    Gb = 77,
    Gd = 78,
    Ge = 79,
    Gf = 80,
    Gh = 81,
    Gi = 82,
    Gl = 83,
    Gm = 84,
    Gn = 85,
    Gp = 86,
    Gq = 87,
    Gr = 88,
    Gs = 89,
    Gt = 90,
    Gu = 91,
    Gw = 92,
    Gy = 93,
    Hk = 94,
    Hm = 95,
    Hn = 96,
    Hr = 97,
    Ht = 98,
    Hu = 99,
    Id = 100,
    Ie = 101,
    Il = 102,
    In = 103,
    Io = 104,
    Iq = 105,
    Ir = 106,
    Is = 107,
    It = 108,
    Jm = 109,
    Jo = 110,
    Jp = 111,
    Ke = 112,
    Kg = 113,
    Kh = 114,
    Ki = 115,
    Km = 116,
    Kn = 117,
    Kp = 118,
    Kr = 119,
    Kw = 120,
    Ky = 121,
    Kz = 122,
    La = 123,
    Lb = 124,
    Lc = 125,
    Li = 126,
    Lk = 127,
    Lr = 128,
    Ls = 129,
    Lt = 130,
    Lu = 131,
    Lv = 132,
    Ly = 133,
    Ma = 134,
    Mc = 135,
    Md = 136,
    Mg = 137,
    Mh = 138,
    Mk = 139,
    Ml = 140,
    Mm = 141,
    Mn = 142,
    Mo = 143,
    Mp = 144,
    Mq = 145,
    Mr = 146,
    Ms = 147,
    Mt = 148,
    Mu = 149,
    Mv = 150,
    Mw = 151,
    Mx = 152,
    My = 153,
    Mz = 154,
    Na = 155,
    Nc = 156,
    Ne = 157,
    Nf = 158,
    Ng = 159,
    Ni = 160,
    Nl = 161,
    No = 162,
    Np = 163,
    Nr = 164,
    Nu = 165,
    Nz = 166,
    Om = 167,
    Pa = 168,
    Pe = 169,
    Pf = 170,
    Pg = 171,
    Ph = 172,
    Pk = 173,
    Pl = 174,
    Pm = 175,
    Pn = 176,
    Pr = 177,
    Ps = 178,
    Pt = 179,
    Pw = 180,
    Py = 181,
    Qa = 182,
    Re = 183,
    Ro = 184,
    Ru = 185,
    Rw = 186,
    Sa = 187,
    Sb = 188,
    Sc = 189,
    Sd = 190,
    Se = 191,
    Sg = 192,
    Sh = 193,
    Si = 194,
    Sj = 195,
    Sk = 196,
    Sl = 197,
    Sm = 198,
    Sn = 199,
    So = 200,
    Sr = 201,
    St = 202,
    Sv = 203,
    Sy = 204,
    Sz = 205,
    Tc = 206,
    Td = 207,
    Tf = 208,
    Tg = 209,
    Th = 210,
    Tj = 211,
    Tk = 212,
    Tm = 213,
    Tn = 214,
    To = 215,
    Tl = 216,
    Tr = 217,
    Tt = 218,
    Tv = 219,
    Tw = 220,
    Tz = 221,
    Ua = 222,
    Ug = 223,
    Um = 224,
    Us = 225,
    Uy = 226,
    Uz = 227,
    Va = 228,
    Vc = 229,
    Ve = 230,
    Vg = 231,
    Vi = 232,
    Vn = 233,
    Vu = 234,
    Wf = 235,
    Ws = 236,
    Ye = 237,
    Yt = 238,
    Rs = 239,
    Za = 240,
    Zm = 241,
    Me = 242,
    Zw = 243,
    Xx = 244,
    A2 = 245,
    O1 = 246,
    Ax = 247,
    Gg = 248,
    Im = 249,
    Je = 250,
    Bl = 251,
    Mf = 252
}

public enum GameState
{
    Menu,
    Edit,
    Play,
    Exit,
    SelectEdit,
    SelectPlay,
    SelectDrawings,
    ResultScreen,
    Update,
    Busy,
    Unknown,
    Lobby,
    MatchSetup,
    SelectMulti,
    RankingVs,
    OnlineSelection,
    OptionsOffsetWizard,
    RankingTagCoop,
    RankingTeam,
    BeatmapImport,
    PackageUpdater,
    Benchmark,
    Tourney,

    Charts
    // spectating,
    // watchingReplay
}

// Extracted as-is from "https://github.com/ppy/osu/blob/101cfffb80577e1910cb741b496743c2427617fa/osu.Game/Online/Multiplayer/MatchTypes/RankedPlay/RankedPlayStage.cs"
public enum RankedPlayStage
{
    /// <summary>
    /// Waiting for clients to join.
    /// </summary>
    WaitForJoin,

    /// <summary>
    /// Period of time before the round starts.
    /// </summary>
    RoundWarmup,

    /// <summary>
    /// Users are discarding cards and drawing new ones.
    /// </summary>
    CardDiscard,

    /// <summary>
    /// Users have finished discarding their cards.
    /// </summary>
    FinishCardDiscard,

    /// <summary>
    /// The active user is selecting a card to play.
    /// </summary>
    CardPlay,

    /// <summary>
    /// The active user has made a selection, both players should now start downloading it.
    /// </summary>
    FinishCardPlay,

    /// <summary>
    /// Period of time before gameplay starts.
    /// </summary>
    GameplayWarmup,

    /// <summary>
    /// Gameplay is in progress.
    /// </summary>
    Gameplay,

    /// <summary>
    /// Users are viewing the gameplay results
    /// </summary>
    Results,

    /// <summary>
    /// The match has concluded.
    /// </summary>
    Ended
}

public class Room(long roomId, Room.User[] users)
{
    public class User(int id, string username, CountryCode country, string? avatarUrl)
    {
        [JsonPropertyName("id")] public int Id { get; } = id;
        [JsonPropertyName("username")] public string Username { get; } = username;
        [JsonPropertyName("countryCode")] public CountryCode Country { get; } = country;
        [JsonPropertyName("avatarUrl")] public string? AvatarUrl { get; } = avatarUrl;
    }

    [JsonPropertyName("roomID")] public long RoomId { get; } = roomId;
    [JsonPropertyName("users")] public User[] Users { get; } = users;
}

public class RankedPlayUserData(long id, int rating, int life, int roundsWon, double damageMultiplier)
{
    [JsonPropertyName("id")] public long Id { get; } = id;
    [JsonPropertyName("rating")] public int Rating { get; } = rating;
    [JsonPropertyName("life")] public int Life { get; } = life;
    [JsonPropertyName("roundsWon")] public int RoundsWon { get; } = roundsWon;
    [JsonPropertyName("damageMultiplier")] public double DamageMultiplier { get; } = damageMultiplier;
}

public class RankedPlay(
    RankedPlayStage stage,
    int currentRound,
    double damageMultiplier,
    double starRating,
    RankedPlayUserData[] users,
    long activeUserId,
    long winningUserId)
{
    [JsonPropertyName("stage")] public RankedPlayStage Stage { get; } = stage;
    [JsonPropertyName("currentRound")] public int CurrentRound { get; } = currentRound;
    [JsonPropertyName("damageMultiplier")] public double DamageMultiplier { get; } = damageMultiplier;
    [JsonPropertyName("starRating")] public double StarRating { get; } = starRating;
    [JsonPropertyName("users")] public RankedPlayUserData[] Users { get; } = users;
    [JsonPropertyName("activeUserId")] public long ActiveUserId { get; } = activeUserId;
    [JsonPropertyName("winningUserId")] public long WinningUserId { get; } = winningUserId;
}

public class Profile(long id, string name)
{
    [JsonPropertyName("id")] public long Id { get; } = id;
    [JsonPropertyName("name")] public string Name { get; } = name;
}

public class Leaderboard(long id, string name, int score, Leaderboard.PlayerCombo combo, double accuracy)
{
    public class PlayerCombo(int current, int max)
    {
        [JsonPropertyName("current")] public int Current { get; } = current;
        [JsonPropertyName("max")] public int Max { get; } = max;
    }

    [JsonPropertyName("id")] public long Id { get; } = id;
    [JsonPropertyName("name")] public string Name { get; } = name;
    [JsonPropertyName("score")] public int Score { get; } = score;
    [JsonPropertyName("combo")] public PlayerCombo Combo { get; } = combo;
    [JsonPropertyName("accuracy")] public double Accuracy { get; } = accuracy;
}

public class Play(double accuracy, Play.PlayCombo combo)
{
    public class PlayCombo(int current, int max)
    {
        [JsonPropertyName("current")] public int Current { get; } = current;
        [JsonPropertyName("max")] public int Max { get; } = max;
    }

    [JsonPropertyName("accuracy")] public double Accuracy { get; } = accuracy;
    [JsonPropertyName("combo")] public PlayCombo Combo { get; } = combo;
}

// public class Menu(Menu.MenuBm bm, GameState state)
// {
//     public class MenuBm(MenuBm.MenuBmTime time)
//     {
//         public class MenuBmTime(int firstObj, int current, int full, int mp3)
//         {
//             [JsonPropertyName("firstObj")] public int FirstObj { get; } = firstObj;
//             [JsonPropertyName("current")] public int Current { get; } = current;
//             [JsonPropertyName("full")] public int Full { get; } = full;
//             [JsonPropertyName("mp3")] public int Mp3 { get; } = mp3;
//         }
//
//         [JsonPropertyName("time")] public MenuBmTime Time { get; } = time;
//     }
//
//     [JsonPropertyName("state")] public GameState State { get; } = state;
//     [JsonPropertyName("bm")] public MenuBm Bm { get; } = bm;
// }

public class State(GameState number, string name)
{
    [JsonPropertyName("number")] public GameState Number { get; } = number;
    [JsonPropertyName("name")] public string Name { get; } = name;
}

public class TosuWebsocketMessage(
    Play play,
    State state,
    Room? room,
    RankedPlay? rankedPlay,
    Profile profile,
    Leaderboard[] leaderboard)
{
    [JsonPropertyName("play")] public Play Play { get; } = play;
    [JsonPropertyName("state")] public State State { get; } = state;
    [JsonPropertyName("room")] public Room? Room { get; } = room;
    [JsonPropertyName("rankedPlay")] public RankedPlay? RankedPlay { get; } = rankedPlay;
    [JsonPropertyName("profile")] public Profile Profile { get; } = profile;
    [JsonPropertyName("leaderboard")] public Leaderboard[] Leaderboard { get; } = leaderboard;
}