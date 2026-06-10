using System.ComponentModel.DataAnnotations;

namespace RankedPlayTwitchChat.Storage.Models;

public class MyRankedUser
{
    [Key] public long Id { get; set; }

    public string Name { get; set; }

    public IList<MyRankedMatch> Matches { get; set; }
    public IList<MyRankedMatchPlayer> Players { get; set; }
}