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
    public interface IGenaricReposatory<T> where T : Modelbase
    {
        public IEnumerable<T> GetAll(bool WithAsNoTracking = true);
        public IQueryable<T> GetAllAsQuerable();
        public T? GetById(int id);

        void Add(T Entity);

        void Update(T Entity);
        void Delete(T Entity);




    }
}
