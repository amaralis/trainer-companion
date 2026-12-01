using Microsoft.EntityFrameworkCore;
using trainer_companion.Database;
using trainer_companion.Models;

namespace trainer_companion.Repositories.Courses
{
    internal class CourseRepository
    {
        public async Task<List<Course>> GetAllCoursesAsync()
        {
            using var ctx = new AppDbContext(); // Dispose of the context is handled by the 'using' statement, which ensures that resources are released when the block is exited.

            return await ctx.Courses.ToListAsync();
        }

        public async Task SaveCourseAsync(Course Course)
        {
            using var context = new AppDbContext(); // Dispose of the context is handled by the 'using' statement, which ensures that resources are released when the block is exited.
            context.Courses.Add(Course);
            await context.SaveChangesAsync();
        }
    }
}
