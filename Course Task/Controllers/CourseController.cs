using Course_Task.Data;
using Course_Task.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Course_Task.Controllers
{
    public class CourseController : Controller
    {
        private ApplicationDbContext _dbContext = new ApplicationDbContext();
        public IActionResult Index()
        {
            var courses = _dbContext.Courses.Include(e => e.Category).ToList();
            return View(courses);
        }


        public IActionResult Enroll(int id)
        {
            var crs = _dbContext.Courses.FirstOrDefault(e => e.Id == id);
            return View(crs);
        }

        [HttpPost]
        public IActionResult Enroll(int CourseID, Student std)
        {
            std.Id = 0;
            _dbContext.Students.Add(std);
            _dbContext.SaveChanges();
            _dbContext.Enrollments.Add(new Enrollment() { CourseId = CourseID, StudentId = std.Id,
                EnrollmentDate = DateTime.UtcNow});
            _dbContext.SaveChanges();
            return RedirectToAction("index" , "Enrollment");
        }
    }
}
