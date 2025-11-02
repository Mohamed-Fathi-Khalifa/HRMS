using HRMS.DataAccess.Data;
using HRMS.Entities.Interfaces;
using HRMS.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.DataAccess.Repositories;

public class HumanResourcesRepository : GenericRepository<HumanResources>, IHumanResourcesRepository
{
    public HumanResourcesRepository(ApplicationDbContext context) : base(context)
    {
    }
}
