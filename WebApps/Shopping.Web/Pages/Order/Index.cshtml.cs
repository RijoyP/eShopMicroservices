using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shopping.Web.Services;

namespace Shopping.Web.Pages.Order
{
    public class IndexModel : PageModel
    {
        private readonly CatelogService _orderService;

        public OrderModel(CatelogService orderService)
        {
            _orderService = orderService;
        }

        public IEnumerable<Order> Orders { get; set; }

        public async Task OnGetAsync()
        {
            Orders = await _orderService.GetOrdersAsync();
        }

        public async Task<IActionResult> OnPostAddToCartAsync(int itemId)
        {
            // You can set quantity as needed, here it's 1 by default
            await _basketService.AddToCartAsync(itemId, 1);
            return RedirectToPage();
        }
    }
}
