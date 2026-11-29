//using SurveyClub.Models;

//namespace SurveyClub.Services
//{
//    public class PollsService(AppDbContext context) : IPollsService
//    {
//        private readonly AppDbContext context=context;



//         IEnumerable<Polls> IPollsService.getAll()
//        {
//            return context.Polls;
//        }

//        public Polls? getById(int id)
//        {
//            return context.Polls.FirstOrDefault(item => item.Id == id);
//        }
//    }
//}

















using Microsoft.EntityFrameworkCore;
using SurveyClub.Models;
using SurveyClub.Repos;

namespace SurveyClub.Services
{
    public class PollsService(IGlobalRepo<Polls> repo) : IGlobalService<Polls>
    {
        //private readonly AppDbContext context = context;
        private readonly IGlobalRepo<Polls> repo=repo;


        

        public async Task<IEnumerable<Polls>> GetAllAsync()
        {
           return    await repo.GetAllAsync();
        }

        public async Task<Polls?> GetByIdAsync(int id)
        {
            return await repo.GetByIdAsync(id);

        }

        public async Task<Polls> AddAsync(Polls entity)
        {
          return await repo.AddAsync(entity);
        }

        public async Task UpdateAsync(Polls entity)
        {
            await repo.UpdateAsync(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
          return  await repo.DeleteAsync(id);
        }

        
    }
}
