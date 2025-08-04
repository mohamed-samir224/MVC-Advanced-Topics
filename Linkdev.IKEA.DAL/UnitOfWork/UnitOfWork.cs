using Linkdev.IKEA.DAL.Presistence.Data;
using Linkdev.IKEA.DAL.Presistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.IKEA.DAL.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork , IDisposable
    {
        private readonly ApplicationDbContext _dbContext;

        public EmployeeReposatory EmployeeReposatory => new EmployeeReposatory(_dbContext);
        public DepartmentReposatory DepartmentReposatory => new DepartmentReposatory(_dbContext);
        public UnitOfWork(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public int Complete()
        {
            return _dbContext.SaveChanges();
        }
        public void Dispose() 
        { 
        
            _dbContext.Dispose();
        
        }
    
    }
}
