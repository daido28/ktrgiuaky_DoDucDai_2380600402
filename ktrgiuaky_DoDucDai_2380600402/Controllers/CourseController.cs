using ktrgiuaky_DoDucDai_2380600402.Models;
using ktrgiuaky_DoDucDai_2380600402.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace ktrgiuaky_DoDucDai_2380600402.Controllers  // Sửa namespace
{
    [Authorize(Roles = "Admin")]
    public class CourseController : Controller
    {
        private readonly ICourseRepository _repo;

        public CourseController(ICourseRepository repo)
        {
            _repo = repo;
        }

        // LIST
        public async Task<IActionResult> Index()
        {
            var courses = await _repo.GetAllAsync();
            return View(courses);
        }

        // CREATE - GET
        public async Task<IActionResult> Create()
        {
            var categories = await _repo.GetCategoriesAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View();
        }

        // CREATE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Course course)
        {
            if (ModelState.IsValid)
            {
                await _repo.AddAsync(course);
                TempData["Success"] = "Thêm học phần thành công!";
                return RedirectToAction("Index");
            }

            var categories = await _repo.GetCategoriesAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View(course);
        }

        // EDIT - GET
        public async Task<IActionResult> Edit(int id)
        {
            var course = await _repo.GetByIdAsync(id);
            if (course == null)
                return NotFound();

            var categories = await _repo.GetCategoriesAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", course.CategoryId);
            return View(course);
        }

        // EDIT - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Course course)
        {
            if (id != course.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                await _repo.UpdateAsync(course);
                TempData["Success"] = "Cập nhật học phần thành công!";
                return RedirectToAction("Index");
            }

            var categories = await _repo.GetCategoriesAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", course.CategoryId);
            return View(course);
        }

        // DELETE - GET (Xác nhận xóa)
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _repo.GetByIdAsync(id);
            if (course == null)
                return NotFound();

            return View(course);
        }

        // DELETE - POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _repo.DeleteAsync(id);
            TempData["Success"] = "Xóa học phần thành công!";
            return RedirectToAction("Index");
        }
    }
}