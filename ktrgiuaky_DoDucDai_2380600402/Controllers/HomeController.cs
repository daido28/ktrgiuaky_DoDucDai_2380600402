using ktrgiuaky_DoDucDai_2380600402.Models;
using ktrgiuaky_DoDucDai_2380600402.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using System.Linq;
using System;
using System.Collections.Generic;

namespace ktrgiuaky_DoDucDai_2380600402.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICourseRepository _repo;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ICourseRepository repo, UserManager<ApplicationUser> userManager)
        {
            _repo = repo;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string searchString, int page = 1)
        {
            int pageSize = 5;
            IEnumerable<Course> courses;

            if (!string.IsNullOrEmpty(searchString))
            {
                courses = await _repo.SearchAsync(searchString);
                ViewBag.SearchString = searchString;
            }
            else
            {
                courses = await _repo.GetAllAsync();
            }

            var totalItems = courses.Count();
            var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            var result = courses
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Kiểm tra enrollment status nếu user đã đăng nhập
            if (User.Identity.IsAuthenticated && User.IsInRole("Student"))
            {
                var userId = _userManager.GetUserId(User);
                foreach (var course in result)
                {
                    // SỬA: Dùng ViewData thay vì ViewBag
                    ViewData["Enrolled_" + course.Id] = await _repo.IsEnrolledAsync(userId, course.Id);
                }
            }

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(result);
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}