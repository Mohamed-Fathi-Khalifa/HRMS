using HRMS.Entities.Interfaces;
using HRMS.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS.Web.Areas.HumanResources.Controllers;

[Area("H")]
[Authorize(Roles = SD.HumanResourcesRole)]
public class DashboardController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    public DashboardController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<IActionResult> Index()
    {
        return View();
    }
}
