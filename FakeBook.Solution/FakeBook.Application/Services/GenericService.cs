using AutoMapper;
using FakeBook.Application.Interfaces;

namespace FakeBook.Application.Services;

public class GenericService<TSaveViewModel, TViewModel, TEntity>(IGenericRepository<TEntity> repository, IMapper mapper)
    where TSaveViewModel : class
    where TViewModel : class
    where TEntity : class
{
    private readonly IGenericRepository<TEntity> _repository = repository;
    private readonly IMapper _mapper = mapper;

    public virtual async Task<TSaveViewModel> Add(TSaveViewModel vm)
    {
        TEntity entity = _mapper.Map<TEntity>(vm);
        entity = await _repository.AddAsync(entity);
        return _mapper.Map<TSaveViewModel>(entity);
    }

    public virtual async Task Update(TSaveViewModel vm, int id)
    {
        TEntity entity = _mapper.Map<TEntity>(vm);
        await _repository.UpdateAsync(entity, id);
    }

    public virtual async Task Delete(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        await _repository.DeleteAsync(entity);
    }

    public virtual async Task<TViewModel> GetById(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return _mapper.Map<TViewModel>(entity);
    }

    public virtual async Task<List<TViewModel>> GetAll()
    {
        var entities = await _repository.GetAllAsync();
        return _mapper.Map<List<TViewModel>>(entities);
    }
}