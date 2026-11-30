using Azure.Core;
using Microsoft.EntityFrameworkCore;
using SurveyClub.DTOs.Request;
using SurveyClub.DTOs.Response;
using SurveyClub.Mapping;
using SurveyClub.Models;
using SurveyClub.Repos;

namespace SurveyClub.Services
{
    public class PollsService(IGlobalRepo<Polls> repo) : IPollsService
    {
        //private readonly AppDbContext context = context;
        private readonly IGlobalRepo<Polls> repo=repo;



        public async Task<IEnumerable<PollResponse>> getAll()
        {
            var res = await repo.GetAllAsync();
            return res.ToPollResponseList();
        }

        public async Task<PollResponse?> getById(int id)
        {
            var res = await repo.GetByIdAsync(id);
            if (res is null) return null;
            return res.ToPollResponse();
        }

        public async Task<PollResponse> add(PollRequest poll)
        {
            var res = await repo.AddAsync(poll.ToPoll());
            return res.ToPollResponse();
        }

        public async Task<PollResponse> update(int id, PollRequest request)
        {
            var entity = request.ToPoll();
            // لو محتاج تظبط الـ Id قبل التعديل:
            // entity.Id = id; 
            await repo.UpdateAsync(entity);
            return entity.ToPollResponse();

        }

        public async Task<bool> delete(int id)
        {
           return   await repo.DeleteAsync(id);
        }
    }
}
