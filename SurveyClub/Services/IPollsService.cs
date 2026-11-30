using Microsoft.AspNetCore.Mvc;
using SurveyClub.DTOs.Request;
using SurveyClub.DTOs.Response;
using SurveyClub.Models;

namespace SurveyClub.Services
{
    public interface IPollsService
    {
        public  Task<IEnumerable<PollResponse>> getAll();
        public Task<PollResponse>? getById(int id);
        public Task<PollResponse> add(PollRequest poll);

        public Task<PollResponse> update(int id, PollRequest poll);
        public Task<bool> delete(int id);
    }
}
