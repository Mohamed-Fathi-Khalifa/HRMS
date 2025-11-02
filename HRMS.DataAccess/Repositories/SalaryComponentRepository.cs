using HRMS.DataAccess.Data;
using HRMS.Entities.Interfaces;
using HRMS.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.DataAccess.Repositories;

public class SalaryComponentRepository : GenericRepository<SalaryComponent>, ISalaryComponentRepository
{
    public SalaryComponentRepository(ApplicationDbContext context) : base(context)
    {
    }
}
