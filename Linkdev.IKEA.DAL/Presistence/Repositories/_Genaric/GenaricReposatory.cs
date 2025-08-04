using Linkdev.IKEA.DAL.DomainModel;
using Linkdev.IKEA.DAL.DomainModel.Departments;
using Linkdev.IKEA.DAL.Presistence.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.IKEA.DAL.Presistence.Repositories._Genaric
{
    public class GenaricReposatory<T> : IGenaricReposatory<T> where T : Modelbase
    {
        
            private protected readonly ApplicationDbContext _DbContext;

            public GenaricReposatory(ApplicationDbContext dbContext)
            {
                _DbContext = dbContext;
            }

            public IEnumerable<T> GetAll(bool WithAsNoTracking = true)
            {
                if (WithAsNoTracking == true)
                    return _DbContext.Set<T>().Where(x => !x.IsDeleted).AsNoTracking().ToList();

                return _DbContext.Set<T>().Where(x => !x.IsDeleted).ToList();
            }

            public IQueryable<T> GetAllAsQuerable()
            {
                return _DbContext.Set<T>();
            }

            public T? GetById(int id)
            {
                return _DbContext.Set<T>().Find(id);
            }
            public void Add(T Entity)
            {
                var department = _DbContext.Set<T>().Add(Entity);
            }
            public void Update(T Entity)
            {
            _DbContext.Entry(Entity).State = EntityState.Detached;

            _DbContext.Set<T>().Update(Entity);
            }
            public void Delete(T Entity)
            {
               Entity.IsDeleted = true;

                _DbContext.Set<T>().Update(Entity);
            }
        } 
}
