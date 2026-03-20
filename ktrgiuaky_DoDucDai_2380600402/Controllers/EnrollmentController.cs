using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ktrgiuaky_DoDucDai_2380600402.Models;
using ktrgiuaky_DoDucDai_2380600402.Repository;
using System.Threading.Tasks;

namespace ktrgiuaky_DoDucDai_2380600402.Controllers
{
    [Authorize(Roles = "Student")]
    public class EnrollmentController : Controller
    {
        private readonly ICourseRepository _repo;
        private readonly UserManager<ApplicationUser> _userManager;

        public EnrollmentController(ICourseRepository repo, UserManager<ApplicationUser> userManager)
        {
            _repo = repo;
            _userManager = userManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enroll(int courseId)
        {
            var userId = _userManager.GetUserId(User);
            var result = await _repo.EnrollCourseAsync(userId, courseId);

            if (result)
                TempData["Success"] = "Đăng ký học phần thành công!";
            else
                TempData["Error"] = "Bạn đã đăng ký học phần này rồi!";

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unenroll(int courseId)
        {
            var userId = _userManager.GetUserId(User);
            var result = await _repo.UnenrollCourseAsync(userId, courseId);

            if (result)
                TempData["Success"] = "Hủy đăng ký thành công!";
            else
                TempData["Error"] = "Không tìm thấy đăng ký!";

            return RedirectToAction("MyCourses");
        }

        public async Task<IActionResult> MyCourses()
        {
            var userId = _userManager.GetUserId(User);
            var courses = await _repo.GetUserEnrollmentsAsync(userId);
            return View(courses);
        }
    }
}