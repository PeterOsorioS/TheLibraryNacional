using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace TheLibraryNacional.Service.Common;

public interface IRepository<T> where T : class
{
    Task AddAsync(T entity);
    void Add(T entity);

    Task AddRangeAsync(IEnumerable<T> entities);
    void AddRange(IEnumerable<T> entities);

    T Get(int id);
    T Get<TKey>(TKey id);

    Task<T> GetAsync(int id);
    Task<T> GetAsync<TKey>(TKey id);

    IEnumerable<T> GetAll(
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        Func<IQueryable<T>, IQueryable<T>>? includes = null
    );

    IEnumerable<TResult> GetAll<TResult>(
       Expression<Func<T, bool>>? filter = null,
       Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
       Func<IQueryable<T>, IQueryable<T>>? includes = null,
       Expression<Func<T, TResult>>? selector = null,
       bool tracking = false
   );

    Task<IEnumerable<T>> GetAllAsync(
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        Func<IQueryable<T>, IQueryable<T>>? includes = null
    );


    Task<IEnumerable<TResult>> GetAllAsync<TResult>(
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        Func<IQueryable<T>, IQueryable<T>>? includes = null,
        Expression<Func<T, TResult>>? selector = null,
        bool tracking = false
    );

    T GetFirstOrDefault(
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IQueryable<T>>? includes = null
    );

    TResult? GetFirstOrDefault<TResult>(
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IQueryable<T>>? includes = null,
        Expression<Func<T, TResult>>? selector = null,
        bool tracking = false
    );

    Task<T?> GetFirstOrDefaultAsync(
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IQueryable<T>>? includes = null
    );

    Task<TResult?> GetFirstOrDefaultAsync<TResult>(
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IQueryable<T>>? includes = null,
        Expression<Func<T, TResult>>? selector = null,
        bool tracking = false
    );

    int GetAllCount();

    // DELETE
    Task Remove(T entity);

}