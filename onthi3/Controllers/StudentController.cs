using Microsoft.AspNetCore.Mvc;
using onthi3.Models;

namespace onthi3.Controllers
{
    public class StudentController : Controller
    {
        private readonly StudentService _service;
        public StudentController(StudentService service)
        {
            _service = service;
        }
        public IActionResult ListStudent()
        {
            var students= _service.GetAllStudents();
            return View(students);
        }
        public IActionResult AddStudent()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddStudent(Student st)
        {
            var item=_service.GetAllStudents().Any(x=>x.Name==st.Name);
            if(item)
            {
                ModelState.AddModelError("Name", "Name already exists");
                return View(st);
            }
            if(!ModelState.IsValid)
            {
                return View(st);
            }
            if (st.Ngaysinh > DateTime.Today)
            {
                ModelState.AddModelError("Ngaysinh", "Ngày sinh không hợp lệ");
                return View(st);
            }
            _service.add(st);
            return RedirectToAction("ListStudent");
        }
        [HttpGet]
        public IActionResult DeleteStudent(int id)
        {
            _service.delete(id);
            return RedirectToAction("ListStudent");
        }
        [HttpGet]
        public IActionResult EditStudent(int id)
        {
            var item = _service.getStudentById(id);
            return View(item);
        }
        [HttpPost]
        public IActionResult EditStudent(Student st)
        {
            _service.update(st);
            return RedirectToAction("ListStudent");
        }
        [HttpGet]
        public IActionResult StudentDetail(int id)
        {
            var item= _service.getStudentById(id);
            return View(item);
        }
    }
}
