using System;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;

namespace DevJr.Repository.Interface
{
    public interface IRepository<T>
    {
        DbContext GetContext();
        string Insert(T entity);
        string Update(T entity);
        string Delete(T entity);
        string Delete(int id);
        IQueryable<T> Filter(string condition);
        IQueryable<T> SearchFor(Expression<Func<T, bool>> predicate);
        IQueryable<T> OrderyByDesc(Expression<Func<T, int>> predicate);
        IQueryable<T> GetAll();
        T GetById(int id);
        int GetCount();
        string SaveChanges();
    }
}