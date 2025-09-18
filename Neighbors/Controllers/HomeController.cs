using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Neighbors.Brokers.Storages;

namespace Neighbors.Controllers
{
    public class HomeController : Controller
    {
        private readonly StorageBroker storageBroker;

        public HomeController(StorageBroker storageBroker)=>
            this.storageBroker = storageBroker;

        public IActionResult Index()
        {
            var villages = this.storageBroker.Villages
                .Include(v => v.Houses)
                    .ThenInclude(h => h.People)
                .ToList();

            return View(villages); 
        }
    }
}
