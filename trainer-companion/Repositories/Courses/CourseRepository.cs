using Microsoft.EntityFrameworkCore;
using trainer_companion.Models;

namespace trainer_companion.Repositories.Courses
{
    internal class CourseRepository
    {
        public async Task<List<Course>> GetAllCoursesAsync()
        {
            // Implementation for fetching courses
            using var ctx = new Database.AppDbContext();

            return await ctx.Courses.ToListAsync();
        }
    }
}
