using System.ComponentModel.DataAnnotations;

namespace RankedPlayTwitchChat.Storage.Models;

public class MyRankedMatch
{
    [Key] public long Id { get; set; }

    public DateTimeOffset Date { get; set; }

    public IList<MyRankedUser> Users { get; set; }
    public IList<MyRankedMatchPlayer> Players { get; set; }
}