using DevJr.Repository.Interface;
using System;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Linq.Dynamic;
using System.Linq.Expressions;
using System.Windows.Forms;

namespace DevJr.Repository
{
    internal class Repository<T> : IRepository<T> where T : class
    {
        private DbContext _context;

        private DbSet<T> DbSet
        {
            get { return _context.Set<T>(); }
        }

        public Repository(DbContext context)
        {
            _context = context;
        }

        public DbContext GetContext()
        {
            return _context;
        }

        public string Insert(T entity)
        {
            DbSet.Add(entity);
            return this.SaveChanges();
        }

        public string Update(T entity)
        {
            if (_context.Entry(entity).State == EntityState.Detached)
            {
                DbSet.Attach(entity);
            }

            _context.Entry(entity).State = EntityState.Modified;
            return this.SaveChanges();
        }

        public string Delete(T entity)
        {
            if (_context.Entry(entity).State == EntityState.Detached)
            {
                DbSet.Attach(entity);
            }
            DbSet.Remove(entity);
            return this.SaveChanges();
        }

        public string Delete(int id)
        {
            T entity = this.DbSet.Find(id);
            if (entity != null)
            {
                DbSet.Remove(entity);
                return this.SaveChanges();
            }
            else
            {
                return "";
            }                
        }

        public IQueryable<T> Filter(string condition)
        {
            return DbSet.Where(condition);
        }

        public IQueryable<T> GetAll()
        {
            return DbSet;
        }

        public T GetById(int id)
        {
            return DbSet.Find(id);
        }

        public int GetCount()
        {
            return DbSet.Count();
        }
        public IQueryable<T> SearchFor(Expression<Func<T, bool>> predicate)
        {
            return DbSet.Where(predicate);
        }

        public string SaveChanges()
        {
            try
            {
                _context.SaveChanges();
                return "";
            }
            catch (DbEntityValidationException erro)
            {
                string mensagem = "";

                foreach (DbEntityValidationResult entityvalidationErrors in erro.EntityValidationErrors)
                {
                    foreach (DbValidationError validationError in entityvalidationErrors.ValidationErrors)
                    {
                        mensagem = string.Format("Entidade: {0} \n Propriedade: {1} \n Erro: {2} \n\r", entityvalidationErrors.Entry, validationError.PropertyName);
                    }
                }
                return mensagem;
            }
            catch (Exception erro)
            {
                if (erro.InnerException != null)
                {
                    if (erro.InnerException.InnerException != null)
                        return erro.InnerException.InnerException.Message;
                    else
                        return erro.InnerException.Message;
                }
                else
                    return erro.Message;
            }
        }

        public IQueryable<T> OrderyByDesc(Expression<Func<T, int>> predicate)
        {
            return DbSet.OrderByDescending(predicate);
        }
    }
}
