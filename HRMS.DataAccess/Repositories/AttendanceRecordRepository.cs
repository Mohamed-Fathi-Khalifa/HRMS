using HRMS.DataAccess.Data;
using HRMS.Entities.Interfaces;
using HRMS.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.DataAccess.Repositories;

public class AttendanceRecordRepository : GenericRepository<AttendanceRecord>, IAttendanceRecordRepository
{
    public AttendanceRecordRepository(ApplicationDbContext context) : base(context)
    {
    }
}
