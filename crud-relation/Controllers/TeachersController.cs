using crud_relation.Db;
using crud_relation.Models;
using Microsoft.AspNetCore.Mvc;

namespace crud_relation.Controllers
{
    public class TeachersController : Controller
    {
        private MyDbContext context;
        public TeachersController(MyDbContext context)
        {
            this.context = context;
        }
        [HttpGet]
        public IActionResult AddTeacher()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddTeacher(Teachers teacher)
        {
            if (!ModelState.IsValid)
            {
                return View("AddTeacher");
            }
            context.Teachers.Add(teacher);
            context.SaveChanges();
            return RedirectToAction("AllTeachers");
        }

        public IActionResult AllTeachers()
        {
            var teachers = context.Teachers.ToList();
            return View(teachers);
        }
        public IActionResult EditTeacher(int id)
        {
           var editTeac = context.Teachers.Find(id);
            return View(editTeac);
        }
        [HttpPost]
        public IActionResult EditTeacher(Teachers editTeacher)
        {
            if (ModelState.IsValid) {
                context.Teachers.Update(editTeacher);
                context.SaveChanges();
                return RedirectToAction("AllTeachers");
            }
            return View("EditTeacher");
        }
        public IActionResult DeleteTeacher(int id)
        {
            var delTeac = context.Teachers.Find(id);
            context.Teachers.Remove(delTeac);
            context.SaveChanges();
            return RedirectToAction("AllTeachers");
        }
    }
}
