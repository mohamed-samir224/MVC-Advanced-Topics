using Linkdev.IKEA.DAL.DomainModel.Departments;
using Linkdev.IKEA.DAL.Presistence.Data;
using Linkdev.IKEA.DAL.Presistence.Repositories._Genaric;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.IKEA.DAL.Presistence.Repositories
{
    public class DepartmentReposatory : GenaricReposatory<Department>, IDepartmentReposatory
    {

        public DepartmentReposatory(ApplicationDbContext DbConntext): base(DbConntext) 
        {
            
        }



    }
}
