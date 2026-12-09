using Microsoft.AspNetCore.Mvc;
using app.Models;
using app.Data;

namespace app.Controllers
{
    public class FormController : Controller
    {
        public readonly AppDbContext _context;

        public FormController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View("Student");
        }

        [HttpPost]
        public IActionResult Index(Student st)
        {
            Console.WriteLine(st.Name);
            Console.WriteLine(st.Age);
            Console.WriteLine(st.Enrollment);
            Console.WriteLine(st.City);


            _context.Students.Add(st);
            _context.SaveChanges();
            return View("Student", st);
        }
    }
}