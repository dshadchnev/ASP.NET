using PromoCodeFactory.Core.Abstractions.Repositories;
using PromoCodeFactory.Core.Domain;
using PromoCodeFactory.Core.Exceptions;
using System.Collections.Concurrent;

namespace PromoCodeFactory.DataAccess.Repositories;

public class InMemoryRepository<T> : IRepository<T> where T : BaseEntity
{
    private readonly ConcurrentDictionary<Guid, T> _data;

    public InMemoryRepository(IEnumerable<T> data)
    {
        _data = new ConcurrentDictionary<Guid, T>(data.Select(e => new KeyValuePair<Guid, T>(e.Id, e)));
    }
    public Task<IReadOnlyCollection<T>> GetAll(CancellationToken ct)
    {
        return Task.FromResult((IReadOnlyCollection<T>)_data.Values);
    }

    public Task<T?> GetById(Guid id, CancellationToken ct)
    {
        if (_data.ContainsKey(id))
            return Task.FromResult<T?>(_data[id]);
        else
            return Task.FromResult<T?>(null);
    }

    public Task Add(T entity, CancellationToken ct)
    {
        if(_data.TryAdd(entity.Id, entity))
            return Task.CompletedTask;
        else
            return Task.FromException(new Exception("Ошибка добавления сущности."));
    }

    public Task Update(T entity, CancellationToken ct)
    {
        if (_data.TryUpdate(entity.Id, entity, entity))
            return Task.CompletedTask;
        else
            return Task.FromException(new EntityNotFoundException(typeof(T), entity.Id));
    }

    public Task Delete(Guid id, CancellationToken ct)
    {
        if (_data.TryRemove(id, out _))
            return Task.CompletedTask;
        else
            return Task.FromException(new EntityNotFoundException(typeof(T), id));
    }
}
