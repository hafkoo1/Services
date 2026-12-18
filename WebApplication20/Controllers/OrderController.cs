using Microsoft.AspNetCore.Mvc;
using Services.Models;
using Services.Services;

namespace Services.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrderService _service;

        public OrderController(IOrderService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(_service.GetAll());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Order order)
        {
            if (!_service.AddOrder(order))
            {
                ModelState.AddModelError("", "Немає такої кількості товару на складі!");
                return View(order);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}