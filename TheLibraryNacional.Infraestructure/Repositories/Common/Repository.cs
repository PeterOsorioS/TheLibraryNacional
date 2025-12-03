using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TheLibraryNacional.Service.Common;

namespace TheLibraryNacional.Persistence.Repositories.Common;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly DbContext _context;
    internal DbSet<T> _dbSet;

    public Repository(DbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    #region Métodos Privados

    private IQueryable<T> BuildQuery(
        Expression<Func<T, bool>>? filter,
        Func<IQueryable<T>, IQueryable<T>>? includes = null,
        bool asNoTracking = false)
    {
        IQueryable<T> query = _dbSet;

        if (filter != null)
        {
            query = query.Where(filter);
        }

        if (includes != null)
        {
            query = includes(query);
        }

        if (asNoTracking)
        {
            query = query.AsNoTracking();
        }

        return query;
    }

    #endregion

    #region Métodos CREATE

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public void Add(T entity)
    {
        _dbSet.Add(entity);
    }

    public async Task AddRangeAsync(IEnumerable<T> entities)
    {
        await _dbSet.AddRangeAsync(entities);
    }

    public void AddRange(IEnumerable<T> entities)
    {
        _dbSet.AddRange(entities);
    }


    #endregion

    #region Métodos READ

    public T Get(int id)
    {
        return _dbSet.Find(id);
    }
    public T Get<TKey>(TKey id)
    {
        return _dbSet.Find(id);
    }

    public async Task<T> GetAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }
    public async Task<T> GetAsync<TKey>(TKey id)
    {
        return await _dbSet.FindAsync(id);
    }
    public IEnumerable<T> GetAll(
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
         Func<IQueryable<T>, IQueryable<T>>? includes = null)
    {
        var query = BuildQuery(filter, includes, asNoTracking: true);

        if (orderBy != null)
        {
            query = orderBy(query);
        }

        return query.ToList();
    }

    public async Task<IEnumerable<T>> GetAllAsync(
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
         Func<IQueryable<T>, IQueryable<T>>? includes = null)
    {
        var query = BuildQuery(filter, includes, asNoTracking: true);

        if (orderBy != null)
        {
            query = orderBy(query);
        }

        return await query.ToListAsync();
    }

    public T? GetFirstOrDefault(
        Expression<Func<T, bool>>? filter = null,
         Func<IQueryable<T>, IQueryable<T>>? includes = null)
    {
        var query = BuildQuery(filter, includes, asNoTracking: true);
        return query.FirstOrDefault();
    }

    public async Task<T?> GetFirstOrDefaultAsync(
        Expression<Func<T, bool>>? filter = null,
         Func<IQueryable<T>, IQueryable<T>>? includes = null)
    {
        var query = BuildQuery(filter, includes, asNoTracking: true);
        return await query.FirstOrDefaultAsync();
    }

    public IEnumerable<TResult> GetAll<TResult>(
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
         Func<IQueryable<T>, IQueryable<T>>? includes = null,
        Expression<Func<T, TResult>>? selector = null,
        bool tracking = false)
    {
        var query = BuildQuery(filter, includes, asNoTracking: !tracking);

        if (orderBy != null)
        {
            query = orderBy(query);
        }

        return (selector != null ? query.Select(selector) : query.Cast<TResult>()).ToList();
    }

    public async Task<IEnumerable<TResult>> GetAllAsync<TResult>(
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
         Func<IQueryable<T>, IQueryable<T>>? includes = null,
        Expression<Func<T, TResult>>? selector = null,
        bool tracking = false)
    {
        var query = BuildQuery(filter, includes, asNoTracking: !tracking);

        if (orderBy != null)
        {
            query = orderBy(query);
        }

        return await (selector != null ? query.Select(selector) : query.Cast<TResult>()).ToListAsync();
    }

    public TResult? GetFirstOrDefault<TResult>(
        Expression<Func<T, bool>>? filter = null,
         Func<IQueryable<T>, IQueryable<T>>? includes = null,
        Expression<Func<T, TResult>>? selector = null,
        bool tracking = false)
    {
        var query = BuildQuery(filter, includes, asNoTracking: !tracking);
        return (selector != null ? query.Select(selector) : query.Cast<TResult>()).FirstOrDefault();
    }

    public async Task<TResult?> GetFirstOrDefaultAsync<TResult>(
        Expression<Func<T, bool>>? filter = null,
         Func<IQueryable<T>, IQueryable<T>>? includes = null,
        Expression<Func<T, TResult>>? selector = null,
        bool tracking = false)
    {
        var query = BuildQuery(filter, includes, asNoTracking: !tracking);
        return await (selector != null ? query.Select(selector) : query.Cast<TResult>()).FirstOrDefaultAsync();
    }

    public int GetAllCount()
    {
        return _dbSet.Count();
    }

    #endregion

    #region Métodos DELETE

    public async Task Remove(T entity)
    {
        _dbSet.Remove(entity);
    }

    #endregion
}