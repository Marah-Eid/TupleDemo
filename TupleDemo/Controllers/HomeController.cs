using Microsoft.AspNetCore.Mvc;
using TupleDemo.Models;

namespace TupleDemo.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // 1?? Create a Student object with sample data
            Student student = new Student()
            {
                Id = 1,
                Name = "Ahmad Ali",
                Age = 22
            };

            // 2?? Create a Course object with sample data
            Course course = new Course()
            {
                CourseId = 101,
                CourseName = "ASP.NET MVC",
                InstructorName = "Eng. Rahma"
            };

            // 3?? Combine both into a Tuple
            var tuple = new Tuple<Student, Course>(student, course);

            // 4?? Pass the Tuple to the View
            return View(tuple);
        }
    }
}