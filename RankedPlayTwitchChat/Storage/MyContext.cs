using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
// using RankedPlayTwitchChat.Storage.Compiled;
using RankedPlayTwitchChat.Storage.Models;

namespace RankedPlayTwitchChat.Storage;

public class MyContext : DbContext
{
    private readonly string _path;
    private readonly ILoggerFactory? _loggerFactory;

    // ReSharper disable once UnassignedGetOnlyAutoProperty
    public DbSet<MyRankedMatch> Matches { get; set; }

    // ReSharper disable once UnassignedGetOnlyAutoProperty
    public DbSet<MyRankedUser> Users { get; set; }

    // ReSharper disable once UnassignedGetOnlyAutoProperty
    public DbSet<MyRankedMatchPlayer> MatchPlayers { get; set; }

    public MyContext(string path, ILoggerFactory? loggerFactory = null)
    {
        _path = path;
        _loggerFactory = loggerFactory;
    }

    [Obsolete("design")]
    public MyContext()
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source={_path};")
            .UseLoggerFactory(_loggerFactory);
        // optionsBuilder.UseModel(MyContextModel.Instance);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<MyRankedMatch>()
            .HasMany(m => m.Users)
            .WithMany(u => u.Matches)
            .UsingEntity<MyRankedMatchPlayer>();
    }
}