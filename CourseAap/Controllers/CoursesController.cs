using CourseAap.Data;
using CourseAap.Models.CourseAap.Models;
using Microsoft.AspNetCore.Mvc;

namespace CourseAap.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CoursesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            try
            {
                var courses = _context.Courses.Where(C => C.IsActive).ToList();
                return View(courses);
            }
            catch (Exception ex)
            {
                return View("Error");
            }
        }

        public IActionResult Create()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return View("Error");
            }
        }

        [HttpPost]
        public IActionResult SaveCreate(Course course)
        {
            try
            {
                var CourseNameIsUnique = IsCourseNameUnique(course.Name);
                if (CourseNameIsUnique is JsonResult jsonResult && jsonResult.Value is string error)
                {
                    ModelState.AddModelError("Name", error);
                    return View(course);
                }

                if (ModelState.IsValid)
                {
                    _context.Courses.Add(course);
                    _context.SaveChanges();
                    TempData["SuccessMessage"] = "Course created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                return View(nameof(Create), course);
            }
            catch (Exception ex)
            {
                return View("Error");
            }
        }

        public IActionResult Edit(int Id)
        {
            try
            {
                var course = _context.Courses.Find(Id);
                if (course is null)
                {
                    return RedirectToAction(nameof(Index));
                }
                return View(course);
            }
            catch (Exception ex)
            {
                return View("Error");
            }
        }

        [HttpPost]
        public IActionResult Edit(Course course)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var CourseNameIsUnique = IsCourseNameUnique(course.Name);
                    if (CourseNameIsUnique is JsonResult jsonResult && jsonResult.Value is string error)
                    {
                        ModelState.AddModelError("Name", error);
                        return View(course);
                    }
                    Console.WriteLine("Muhmemdfwe");
                    _context.Courses.Update(course);
                    _context.SaveChanges();
                    TempData["SuccessMessage"] = "Course updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                return View(course);
            }
            catch (Exception ex)
            {
                return View("Error");
            }
        }

        public IActionResult Delete(int Id)
        {
            try
            {
                var course = _context.Courses.Find(Id);
                if (course == null)
                {
                    return RedirectToAction(nameof(Index));
                }
                _context.Remove(course);
                _context.SaveChanges(true);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                return View("Error");
            }
        }

        [AcceptVerbs("GET", "POST")]
        public IActionResult IsCourseNameUnique(string name)
        {
            try
            {
                bool CourseIsExist = _context.Courses.Any(c => c.Name.ToLower() == name.ToLower());
                if (CourseIsExist)
                {
                    return Json($"{name} Course Is Already Exist You Should Covert This Name and Choose another");
                }

                return Json(true);
            }
            catch (Exception ex)
            {
                return Json(false);
            }
        }
    }
}
