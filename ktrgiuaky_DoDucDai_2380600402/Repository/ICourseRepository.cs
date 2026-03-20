using ktrgiuaky_DoDucDai_2380600402.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ktrgiuaky_DoDucDai_2380600402.Repository
{
    public interface ICourseRepository
    {
        Task<IEnumerable<Course>> GetAllAsync();
        Task<Course> GetByIdAsync(int id);
        Task AddAsync(Course course);
        Task UpdateAsync(Course course);
        Task DeleteAsync(int id);
        Task<IEnumerable<Course>> SearchAsync(string keyword);

        // Thêm các method mới
        Task<bool> EnrollCourseAsync(string userId, int courseId);
        Task<bool> UnenrollCourseAsync(string userId, int courseId);
        Task<bool> IsEnrolledAsync(string userId, int courseId);
        Task<IEnumerable<Course>> GetUserEnrollmentsAsync(string userId);
        Task<IEnumerable<Category>> GetCategoriesAsync();
    }
}