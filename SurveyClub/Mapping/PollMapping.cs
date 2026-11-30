using SurveyClub.DTOs.Request;
using SurveyClub.DTOs.Response;
using SurveyClub.Models;

namespace SurveyClub.Mapping
{
    public static class MappingExtensions
    {
        public static Polls ToPoll(this PollRequest request)
        {
            return new Polls
            {
                
                Title = request.Title,
                Description = request.Description,
            };
        }

        public static IEnumerable<Polls> ToPollList(this IEnumerable<PollRequest> request)
        {
            return request.Select(item => item.ToPoll());
        }



        public static PollResponse ToPollResponse(this Polls response)
        {
            return new PollResponse
            {
                Id = response.Id,

                Title = response.Title,
                Description = response.Description,
            };
        }

        public static IEnumerable<PollResponse> ToPollResponseList(this IEnumerable<Polls> response)
        {
            return response.Select(i => i.ToPollResponse());
        }
    }
}

