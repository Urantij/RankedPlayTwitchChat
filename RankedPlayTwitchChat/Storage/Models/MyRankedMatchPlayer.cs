using System.ComponentModel.DataAnnotations.Schema;

namespace RankedPlayTwitchChat.Storage.Models;

public class MyRankedMatchPlayer
{
    public long UserId { get; set; }
    [ForeignKey(nameof(UserId))] public MyRankedUser User { get; set; }

    public long MatchId { get; set; }
    [ForeignKey(nameof(MatchId))] public MyRankedMatch Match { get; set; }

    public bool? Win { get; set; }
}