
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

using WebShopApp.Infrastructure.Data.Domain;

namespace WebShopApp.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class ClientController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ClientController(
            UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var clients = await _userManager.GetUsersInRoleAsync("Client");

            return View(clients
                .OrderBy(x => x.LastName)
                .ThenBy(x => x.FirstName)
                .ToList());
        }
    }
}
