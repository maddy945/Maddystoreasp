using MaddysStore.Web.Constants;
using MaddysStore.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MaddysStore.Web.Controllers.Admin;

[Authorize(Roles = Roles.Admin)]
[Route("Admin")]
public class DashboardController : Controller
{
    private readonly IReportService _reports;

    public DashboardController(IReportService reports) => _reports = reports;

    [HttpGet("")]
    public async Task<IActionResult> Index() => View(await _reports.GetDashboardAsync());
}
