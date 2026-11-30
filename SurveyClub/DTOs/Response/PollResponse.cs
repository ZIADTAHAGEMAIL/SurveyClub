using System.ComponentModel.DataAnnotations;

namespace SurveyClub.DTOs.Response
{
    public class PollResponse
    {
        [Required]
        public int Id { get; set; }
        [Required]
        [Length(5,100)]
        public string Title { get; set; }

        public string? Description { get; set; }
    }
}
