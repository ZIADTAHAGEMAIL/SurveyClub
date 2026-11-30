using System.ComponentModel.DataAnnotations;

namespace SurveyClub.DTOs.Request
{
    public class PollRequest
    {
        [Required]
        [Length(5, 100)]
        public string Title { get; set; }

        public string? Description { get; set; }
    }
}
