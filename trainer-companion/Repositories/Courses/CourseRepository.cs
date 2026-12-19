using Microsoft.EntityFrameworkCore;
using trainer_companion.Database;
using trainer_companion.dto;
using trainer_companion.Models;

namespace trainer_companion.Repositories.Courses
{
    internal class CourseRepository
    {
        public async Task<List<Course>> GetAllCoursesAsync()
        {
            using var context = new AppDbContext(); // Dispose of the context is handled by the 'using' statement, which ensures that resources are released when the block is exited.

            return await context.Courses.
                Include(c => c.Institution).
                ToListAsync();
        }

        public async Task<Course?> GetCourseByIdAsync(int id)
        {
            using var context = new AppDbContext(); // Dispose of the context is handled by the 'using' statement, which ensures that resources are released when the block is exited.
            return await context.Courses.SingleAsync(c => c.Id == id);
        }
        
        /// <summary>
        /// Returns an object where Course is the requested <see cref="Course" /> and TraineeCount is the number of <see cref="Trainee"/>s enrolled.
        /// </summary>
        /// <param name="cId"></param>
        /// <returns></returns>
        public async Task<CourseOverviewData?> GetOverviewDataAsync(int cId)
        {
            using var context = new AppDbContext(); // Dispose of the context is handled by the 'using' statement, which ensures that resources are released when the block is exited.
            return await context.Courses
                .Where(c => c.Id == cId)
                .Select(c => new CourseOverviewData
                {
                    Course = c,
                    TraineeCount = c.Trainees.Count
                })
                .FirstOrDefaultAsync();
        }

        public async Task<Course> SaveCourseAsync(Course course)
        {
            using var context = new AppDbContext(); // Dispose of the context is handled by the 'using' statement, which ensures that resources are released when the block is exited.
            context.Courses.Add(course);
            await context.SaveChangesAsync();
            Course newCourse = await context.Courses.SingleAsync(c => c.Id == course.Id);

            return newCourse;
        }

        public async Task<Course> UpdateCourseAsync(int id, string newName, Course.Types newType)
        {
            using var context = new AppDbContext(); // Dispose of the context is handled by the 'using' statement, which ensures that resources are released when the block is exited.
            Course course = await context.Courses.SingleAsync(c => c.Id == id);
            course.Name = newName;
            course.Type = newType;

            await context.SaveChangesAsync();
            return course;
        }

        public async Task DeleteCourseAsync(Course course)
        {
            using var context = new AppDbContext();
            context.Remove(await context.Courses.SingleAsync(c => course.Id == c.Id));
            await context.SaveChangesAsync();
        }

        public async Task EnrollNewTraineeAsync(Trainee trainee, int courseId)
        {
            using var context = new Database.AppDbContext();
            Course course = await context.Courses
                .SingleAsync(c => c.Id == courseId);
            trainee.Courses.Add(course);
            context.Trainees.Add(trainee);
            await context.SaveChangesAsync();
        }
    }
}
