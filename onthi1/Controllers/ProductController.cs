using Microsoft.AspNetCore.Mvc;
using onthi1.Models;

namespace onthi1.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductService _service=new ProductService();
        
        public IActionResult ListProduct()
        {
            var products=_service.getAll();
            return View(products);
        }
        public IActionResult AddProduct()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddProduct(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }
            _service.add(product);
            return RedirectToAction("ListProduct");
        }
        [HttpGet]
        public IActionResult DeleteProduct(int id)
        {
            
            _service.delete(id);
            return RedirectToAction("ListProduct");
        }
        [HttpGet]
        public IActionResult ProductDetail(int id)
        {
            var item=_service.getProductById(id);
            return View(item);
        }
        [HttpGet]
        public IActionResult EditProduct(int id)
        {
            var item=_service.getProductById(id);
            return View(item);
        }
        [HttpPost]
        public IActionResult EditProduct(Product p)
        {
            _service.update(p);
            return RedirectToAction("ListProduct");
        }
    }
}
