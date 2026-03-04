using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Player2.Models
{
    public class Video
    {
        public int Id { get; set; }
        public required string VideoUrl { get; set; }
        public required string VideoType { get; set; }
        public string? IntroStartTime { get; set; }
        public string? IntroEndTime { get; set; }
        public string? RecapStartTime { get; set; }
        public string? RecapEndTime { get; set; }
        public string? OutroStartTime { get; set; }
        public string? NextVideoUrl { get; set; }

        [BindNever]
        public string? UserId { get; set; } // foreign key

        [ForeignKey("UserId")]
        [JsonIgnore]
        public ApplicationUser? User { get; set; }
    }
}
