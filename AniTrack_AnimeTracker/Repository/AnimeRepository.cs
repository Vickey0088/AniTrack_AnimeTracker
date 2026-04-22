using AniTrack_AnimeTracker.Data;
using AniTrack_AnimeTracker.Models;

namespace AniTrack_AnimeTracker.Repository
{
    public class AnimeRepository : IAnimeRepository
    {
        private readonly AnimeDbContext Context;

        public AnimeRepository(AnimeDbContext context)
        {
            Context = context;
        }

        public void Add(Anime anime)
        {
           Context.Add(anime);
           Context.SaveChanges();
        }

        public void Delete(int id)
        {
            var anime = Context.anime.Find(id);
            if (anime!= null)
            {
                Context.anime.Remove(anime);
                Context.SaveChanges();
            }
        }

        public IEnumerable<Anime> GetAll()
        {
           var anime = Context.anime.ToList();
            return anime;
        }

        public Anime GetById(int Id)
        {
            var anime = Context.anime.Find(Id);
            return anime;
        }

        public void Update(Anime anime)
        {
            Context.anime.Update(anime);
            Context.SaveChanges();
        }
    }
}
