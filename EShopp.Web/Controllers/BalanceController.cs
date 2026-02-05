using EShopp.Aplication.Abstacts;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EShopp.Web.Controllers
{
    public class BalanceController : Controller
    {
        private readonly IBalanceService _balanceService;

        public BalanceController(IBalanceService balanceService)
        {
            _balanceService = balanceService;
        }

        public async Task<IActionResult> Index()
        {
            var balance = await _balanceService.GetBalanceAsync();
            ViewBag.Balance = balance;
            return View();
        }
    }
}