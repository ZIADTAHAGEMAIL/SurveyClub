

using SurveyClub.Repos;
using SurveyClub.Services;

public class GlobalService<T> : IGlobalService<T> where T : class
{
    protected readonly IGlobalRepo<T> _repository;

    public GlobalService(IGlobalRepo<T> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<T>> GetAllAsync()
        => await _repository.GetAllAsync();

    public async Task<T?> GetByIdAsync(int id)
        => await _repository.GetByIdAsync(id);

    public async Task<T> AddAsync(T entity)
    {
        await _repository.AddAsync(entity);
        //await _repository.Save();
        return entity;
    }

    public async Task UpdateAsync(T entity)
    {
        await _repository.UpdateAsync(entity);
        //await _repository.sa();
    }

    public async Task<bool> DeleteAsync(int id)
    { return await _repository.DeleteAsync(id); }



    //Task IGlobalService<T>.SaveAsync()
    //{
    //    return
    //      _repository.SaveChangesAsync();
    //}
}