using System.ComponentModel.DataAnnotations;

namespace AniTrack_AnimeTracker.Models
{
    public class Anime
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "You can't add a show without a title!")]
        [StringLength(100)]
        public string Title { get; set; } 

        [StringLength(50)]
        public string Genre { get; set; }

        [Display(Name = "Current Episode")]
        [Range(0, 5000, ErrorMessage = "Episode count must be a positive number.")]
        public int CurrentEpisode { get; set; }

        [Display(Name = "Total Episodes")]
        public int? TotalEpisodes { get; set; } 

        [Range(1, 10, ErrorMessage = "Rate it between 1 and 10!")]
        public int? Rating { get; set; }

        public WatchStatus Status { get; set; }
    }

    public enum WatchStatus
    {
        [Display(Name = "Plan to Watch")]
        PlanToWatch,
        Watching,
        Completed,
        Dropped
    }
}
