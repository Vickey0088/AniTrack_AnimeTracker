using AniTrack_AnimeTracker.Models;
using AniTrack_AnimeTracker.Repository;
using Microsoft.AspNetCore.Mvc;

namespace AniTrack_AnimeTracker.Controllers
{
    public class AnimeController : Controller
    {
        private readonly IAnimeRepository Repository;
        public AnimeController(IAnimeRepository repository)
        {
            Repository = repository;
        }

        public IActionResult ShowAll()
        {
            var anime = Repository.GetAll();
            return View(anime);
        }

        public IActionResult ShowById(int id)
        {
            var anime = Repository.GetById(id);
            return View(anime);
        }

        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Anime anime)
        {
            if (ModelState.IsValid)
            {
                Repository.Add(anime);
                return RedirectToAction("ShowAll");
            }
            return View(anime);
        }

        public IActionResult Edit(int id)
        {
            var anime = Repository.GetById(id);
            return View(anime);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit( Anime anime)
        {
            if (ModelState.IsValid)
            {
                Repository.Update(anime);
                return RedirectToAction("ShowAll");
            }
            return View(anime);
        }

        public IActionResult Delete(int id)
        {
            var anime = Repository.GetById(id);
            return View(anime);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            Repository.Delete(id);
            return RedirectToAction("ShowAll");
        }
    }
}
