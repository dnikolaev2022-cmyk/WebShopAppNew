
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using WebShopApp.Infrastructure.Data;
using WebShopApp.Infrastructure.Data.Domain;
using WebShopApp.Models.Statistic;

namespace WebShopApp.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class StatisticController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public StatisticController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var clients = await _userManager
                .GetUsersInRoleAsync("Client");

            var productsCount = await _context.Products.CountAsync();

            var orders = await _context.Orders.ToListAsync();

            StatisticVM model = new StatisticVM
            {
                ClientsCount = clients.Count,
                ProductsCount = productsCount,
                OrdersCount = orders.Count,
                TotalRevenue = orders.Sum(x => x.TotalPrice)
            };

            return View(model);
        }
    }
}

