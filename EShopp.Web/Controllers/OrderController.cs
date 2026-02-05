using EShopp.Aplication.Abstacts;
using EShopp.DAL.UnitOfWork;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace EShopp.Web.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;
        private readonly ISaleService _saleService;
        private readonly IBalanceService _balanceService;

        public OrderController(IOrderService orderService, IProductService productService,
                              ISaleService saleService, IBalanceService balanceService)
        {
            _orderService = orderService;
            _productService = productService;
            _saleService = saleService;
            _balanceService = balanceService;
        }

        [HttpGet]
        public async Task<IActionResult> CreateOrder()
        {
            var products = await _productService.GetAllProductAsync();

            ViewBag.Products = products.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = $"{p.Name} - {p.Price}₼"
            }).ToList();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(Dictionary<int, int> productQuantities)
        {
            await _orderService.AddOrderAsync(productQuantities);
            return RedirectToAction("GetAllOrders");
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return View(orders);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            await _orderService.RemoveOrderAsync(id);
            return RedirectToAction("GetAllOrders");
        }

        [HttpPost]
        public async Task<IActionResult> BuyOrder(int id)
        {
            try
            {
                var order = await _orderService.GetOrderByIdAsync(id);
                if (order == null)
                {
                    TempData["ErrorMessage"] = "Order not found!";
                    return RedirectToAction("GetAllOrders");
                }

                var allSales = await _saleService.GetAllSalesAsync();
                if (allSales.Any(s => s.OrderId == id))
                {
                    TempData["ErrorMessage"] = "This order has already been purchased!";
                    return RedirectToAction("GetAllOrders");
                }

                var currentBalance = await _balanceService.GetBalanceAsync();
                if (currentBalance < order.TotalPrice)
                {
                    TempData["ErrorMessage"] = $"Insufficient balance! Current: {currentBalance}₼, Required: {order.TotalPrice}₼";
                    return RedirectToAction("GetAllOrders");
                }

                await _balanceService.UpdateBalanceAsync(currentBalance - order.TotalPrice);

                await _saleService.CreateSaleFromOrderAsync(id);

                TempData["SuccessMessage"] = $"Order #{id} purchased successfully for {order.TotalPrice}₼!";
                return RedirectToAction("GetAllSales", "Sale");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
                return RedirectToAction("GetAllOrders");
            }
        }
    }
}