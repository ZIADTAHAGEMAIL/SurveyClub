using Microsoft.EntityFrameworkCore;
using SurveyClub.Models;

namespace SurveyClub.Repos
{
    public class GlobalRepo<T>(AppDbContext context):IGlobalRepo<T> where T : class
    { 

        private readonly AppDbContext context = context;




        public async Task<IEnumerable<T>> GetAllAsync()
        {

           return await context.Set<T>().AsNoTracking().ToListAsync();
          
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await context.Set<T>().FindAsync(id);
        }

        public async Task<T> AddAsync(T entity)
        {
            await context.Set<T>().AddAsync(entity);
            await SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(T entity)
        {
             context.Set<T>().Update(entity);
            await SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity is null)
                return false;

            context.Set<T>().Remove(entity);
            await SaveChangesAsync();

            return true;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await context.SaveChangesAsync();
        }
    }
}
