using AniTrack_AnimeTracker.Models;

namespace AniTrack_AnimeTracker.Repository
{
    public interface IAnimeRepository
    {
        IEnumerable<Anime> GetAll();
        Anime GetById(int Id);
        void Add(Anime anime);
        void Update(Anime anime);
        void Delete(int id);
    }
}
