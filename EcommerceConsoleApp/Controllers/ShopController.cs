using Microsoft.AspNetCore.Mvc;
using EcommerceConsoleApp.Models;
using EcommerceConsoleApp.Services;

namespace EcommerceConsoleApp.Controllers
{
    public class ShopController : Controller
    {
        private readonly ProductRepository _repo;
        private readonly OrderService _service;
        private readonly List<CartItem> _item;

        public ShopController(ProductRepository repo, OrderService service, List<CartItem> item)
        {
            _repo = repo;
            _service = service;
            _item = item;
        }
        // list products
        public IActionResult Index()
        {
            var products = _repo.GetAll();
            return View(products);
        }

        //add to cart
        public IActionResult AddToCart(int id)
        {
            var product = _repo.GetById(id);

            if (product != null)
            {
                var item = _item.FirstOrDefault(c => c.Product.Id == id);
                if (item != null)
                    item.Quantity++;
                else
                    _item.Add(new CartItem { Product = product, Quantity = 1});
            }
            return RedirectToAction("Index");
        }
        public IActionResult Cart()
        {
            return View(_item);
        }

        public IActionResult Checkout()
        {
            if (_item.Any())
            {
                var order = new Order { Items = new List<CartItem>(_item) };
                _service.PlaceOrder(order);
                _item.Clear();
                ViewBag.Message = "Order placed successfully!";
                return View("Success");
            }
            return RedirectToAction("Cart");
        }
    }
}
