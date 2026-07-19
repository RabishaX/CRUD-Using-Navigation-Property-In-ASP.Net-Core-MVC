using crud_relation.Db;
using crud_relation.Models;
using Microsoft.AspNetCore.Mvc;

namespace crud_relation.Controllers
{
    public class StudentsController : Controller
    {
        private MyDbContext context;
        public StudentsController(MyDbContext context) 
        {
            this.context = context;
        }
        [HttpGet]
        public IActionResult AddStudent()
        {
            return View();
        }
        
    }
}
