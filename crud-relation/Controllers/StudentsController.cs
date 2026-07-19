using crud_relation.Db;
using crud_relation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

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
            var teacherdata = context.Teachers.ToList();
            var selectlist = new SelectList(teacherdata,"TeacherId","TeacherName");
            ViewBag.teacherlist = selectlist;
            return View();
        }
        [HttpPost]
        public IActionResult AddStudent(Students students)
        {
            if (ModelState.IsValid)
            {
                context.Students.Add(students);
                context.SaveChanges();
                return RedirectToAction("AllStudents");
            }
            return View("AddStudent");
        }
        
        public IActionResult AllStudents()
        {
           var allstudents = context.Students.Include(t => t.Teachers).ToList();
            return View(allstudents);
        }
        public IActionResult DeleteStudent(int id)
        {
            var delStd = context.Students.Find(id);
            context.Students.Remove(delStd);
            context.SaveChanges();
            return View("AllStudents");
        }

        public IActionResult EditStudent(int id)
        {
            var editstd = context.Students.Find(id);
            var teacherdata = context.Teachers.ToList();
            var selectlist = new SelectList(teacherdata, "TeacherId", "TeacherName");
            ViewBag.teacherlist = selectlist;
            return View(editstd);
        }
        [HttpPost]
        public IActionResult EditStudent(Students students)
        {
            if (ModelState.IsValid)
            {
                context.Students.Update(students);
                context.SaveChanges();
                return RedirectToAction("AllStudents");
            }
            return View("EditStudent");
        }
    }
}
