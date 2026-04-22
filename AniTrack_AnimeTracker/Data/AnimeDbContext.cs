using AniTrack_AnimeTracker.Models;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace AniTrack_AnimeTracker.Data
{
    public class AnimeDbContext : DbContext
    {
        public AnimeDbContext(DbContextOptions<AnimeDbContext> options): base(options) { }
        public DbSet<Anime> anime { get; set; }
    }
}
