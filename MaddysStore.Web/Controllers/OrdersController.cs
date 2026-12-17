using MaddysStore.Web.Extensions;
using MaddysStore.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MaddysStore.Web.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly IOrderService _orders;

    public OrdersController(IOrderService orders) => _orders = orders;

    [HttpGet]
    public async Task<IActionResult> Index() =>
        View(await _orders.GetCustomerOrdersAsync(User.GetUserId()));

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var order = await _orders.GetCustomerOrderAsync(User.GetUserId(), id);
        return order is null ? NotFound() : View(order);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await _orders.CancelByCustomerAsync(User.GetUserId(), id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Details), new { id });
    }
}
