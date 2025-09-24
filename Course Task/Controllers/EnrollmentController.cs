using Course_Task.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Course_Task.Controllers
{
    public class EnrollmentController : Controller
    {
        private ApplicationDbContext _dbContext = new ApplicationDbContext();
        public IActionResult Index()
        {
            var enrollments = _dbContext.Enrollments.Include(e=>e.Course).Include(e=>e.Student).ToList();
            return View(enrollments);
        }
    }
}
