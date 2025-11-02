using HRMS.DataAccess.Data;
using HRMS.Entities.Interfaces;
using HRMS.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.DataAccess.Repositories;

public class JobTitleRepository : GenericRepository<JobTitle>, IJobTitleRepository
{
    public JobTitleRepository(ApplicationDbContext context) : base(context)
    {
    }
}
