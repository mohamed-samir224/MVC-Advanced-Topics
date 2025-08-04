using Linkdev.IKEA.DAL.Presistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.IKEA.DAL.UnitOfWork
{
    public interface IUnitOfWork 
    {
        public EmployeeReposatory EmployeeReposatory { get;  }
        public DepartmentReposatory DepartmentReposatory { get; }

        int Complete();

        void Dispose();

    }
}
