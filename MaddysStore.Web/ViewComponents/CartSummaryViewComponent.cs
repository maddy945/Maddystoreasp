using MaddysStore.Web.Extensions;
using MaddysStore.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MaddysStore.Web.ViewComponents;

public class CartSummaryViewComponent : ViewComponent
{
    private readonly ICartService _cart;

    public CartSummaryViewComponent(ICartService cart) => _cart = cart;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (UserClaimsPrincipal.Identity?.IsAuthenticated != true)
        {
            return View(0);
        }

        var count = await _cart.GetItemCountAsync(UserClaimsPrincipal.GetUserId());
        return View(count);
    }
}
