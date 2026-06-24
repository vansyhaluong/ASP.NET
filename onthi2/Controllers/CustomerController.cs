using Microsoft.AspNetCore.Mvc;
using onthi2.Models;

namespace onthi2.Controllers
{
    public class CustomerController : Controller
    {
        private readonly CustomerService _service;
        public CustomerController(CustomerService service)
        {
            _service = service;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult ListCustomer()
        {
            var customers=_service.GetAllCustomers();
            return View(customers);
        }
        public IActionResult AddCustomer()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddCustomer(Customer c)
        {
            var item=_service.GetAllCustomers().Any(x=>x.Name==c.Name);
            if (item)
            {
                ModelState.AddModelError("Name", "Customer name already exists.");
                return View(c);
            }
            if (c.Birthday > DateTime.Today)
            {
                ModelState.AddModelError("Birthday", "Birthday cannot be in the future.");
                return View(c);
            }
            if(!ModelState.IsValid)
            {
                return View(c);
            }
            _service.add(c);
            return RedirectToAction("ListCustomer");
        }
        public IActionResult DetailCustomer(int id)
        {
            var customer=_service.GetCustomerById(id);
            return View(customer);
        }
        [HttpGet]
        public IActionResult DeleteCustomer(int id)
        {
            _service.delete(id);
            return RedirectToAction("ListCustomer");
        }
        [HttpGet]
        public IActionResult UpdateCustomer(int id)
        {
            var customer=_service.GetCustomerById(id);
            return View(customer);
        }
        [HttpPost]
        public IActionResult UpdateCustomer(Customer c)
        {
            _service.update(c);
            return RedirectToAction("ListCustomer");
        }
    }
}
