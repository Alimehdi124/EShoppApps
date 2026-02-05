using EShopp.Aplication.Abstacts;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EShopp.Web.Controllers
{
    public class SaleController : Controller
    {
        private readonly ISaleService _saleService;

        public SaleController(ISaleService saleService)
        {
            _saleService = saleService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllSales()
        {
            var sales = await _saleService.GetAllSalesAsync();
            return View(sales);
        }
    }
}