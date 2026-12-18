
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using WebShopApp.Infrastructure.Data;

namespace WebShopApp.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .Include(x => x.Product)
                .Include(x => x.User)
                .OrderByDescending(x => x.OrderDate)
                .ToListAsync();

            return View(orders);
        }
    }
}

