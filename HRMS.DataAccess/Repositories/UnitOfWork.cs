using HRMS.DataAccess.Data;
using HRMS.Entities.Interfaces;
using HRMS.Entities.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.DataAccess.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public IApplicationUserRepository ApplicationUser { get; }
    public IAttendanceRecordRepository AttendanceRecord { get; }
    public IDepartmentRepository Department { get; }
    public IEmployeeDocumentRepository EmployeeDocument { get; }
    public IEmployeeRepository Employee { get; }
    public IHumanResourcesRepository HumanResources { get; }
    public IJobTitleRepository JobTitle { get; }
    public ILeaveRequestRepository LeaveRequest { get; }
    public ILeaveTypeRepository LeaveType { get; }
    public IPayslipDetailRepository PayslipDetail { get; }
    public IPayslipRepository Payslip { get; }
    public ISalaryComponentRepository SalaryComponent { get; }


    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        ApplicationUser = new ApplicationUserRepository(_context);
        AttendanceRecord = new AttendanceRecordRepository(_context);
        Department = new DepartmentRepository(_context);
        EmployeeDocument = new EmployeeDocumentRepository(_context);
        Employee = new EmployeeRepository(_context);
        HumanResources = new HumanResourcesRepository(_context);
        JobTitle = new JobTitleRepository(_context);
        LeaveRequest = new LeaveRequestRepository(_context);
        LeaveType = new LeaveTypeRepository(_context);
        PayslipDetail = new PayslipDetailRepository(_context);
        Payslip = new PayslipRepository(_context);
        SalaryComponent = new SalaryComponentRepository(_context);
    }

    public async Task<int> SaveChangesAsync()
    {
        foreach (var entry in _context.ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Modified)
            {
                var updatedAtProperty = entry.Properties.FirstOrDefault(p => p.Metadata.Name == "UpdatedAt");
                if (updatedAtProperty is not null)
                {
                    updatedAtProperty.CurrentValue = DateTime.UtcNow;
                }
            }
        }
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
