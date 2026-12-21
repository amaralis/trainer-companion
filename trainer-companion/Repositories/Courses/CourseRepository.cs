using Microsoft.EntityFrameworkCore;
using trainer_companion.Database;
using trainer_companion.dto;
using trainer_companion.Models;

namespace trainer_companion.Repositories.Courses
{
    internal class CourseRepository
    {
        public async Task<List<CourseListItemData>> GetListItemDataAsync()
        {
            using var context = new AppDbContext(); // Dispose of the context is handled by the 'using' statement, which ensures that resources are released when the block is exited.

            return await context.Courses
                .Select(c => new CourseListItemData
                {
                    Id = c.Id,
                    Name = c.Name,
                    InstitutionName = c.Institution.Name,
                    InstitutionEmail = c.Institution.Email,
                    TraineeCount = c.Trainees.Count
                })
                .ToListAsync();
        }

        public async Task<Course?> GetByIdAsync(int id)
        {
            using var context = new AppDbContext(); // Dispose of the context is handled by the 'using' statement, which ensures that resources are released when the block is exited.
            return await context.Courses.SingleAsync(c => c.Id == id);
        }
        
        public async Task<List<TraineeCoursesListItemData>> GetByTraineeIdAsync(int traineeId)
        {
            using var context = new AppDbContext();

            return await context.Courses
                .Where(c => c.Trainees.Any(t => t.Id == traineeId))
                .Select(c => new TraineeCoursesListItemData
                {
                    CourseName = c.Name,
                    CourseType = c.TypeDisplayName,
                    CourseInstitutionName = c.Institution.Name,
                    CourseInstitutionEmail = c.Institution.Email,
                    CourseTraineeCount = c.Trainees.Count
                })
                .ToListAsync();
        }
        
        /// <summary>
        /// Returns an object where Course is the requested <see cref="Course" /> and TraineeCount is the number of <see cref="Trainee"/>s enrolled.
        /// </summary>
        /// <param name="cId"></param>
        /// <returns></returns>
        public async Task<CourseOverviewData> GetOverviewDataAsync(int cId)
        {
            using var context = new AppDbContext(); // Dispose of the context is handled by the 'using' statement, which ensures that resources are released when the block is exited.
            return await context.Courses
                .Where(c => c.Id == cId)
                .Select(c => new CourseOverviewData
                {
                    Course = c,
                    TraineeCount = c.Trainees.Count
                })
                .SingleAsync();
        }
        
        public async Task<CourseSummaryData> GetSummaryDataAsync(int cId)
        {
            using var context = new AppDbContext(); // Dispose of the context is handled by the 'using' statement, which ensures that resources are released when the block is exited.
            return await context.Courses
                .Where(c => c.Id == cId)
                .Select(c => new CourseSummaryData
                {
                    Id = c.Id,
                    Name = c.Name,
                    TraineeCount = c.Trainees.Count,
                    Type = c.TypeDisplayName
                })
                .SingleAsync();
        }

        public async Task<Course> SaveAsync(Course course)
        {
            using var context = new AppDbContext(); // Dispose of the context is handled by the 'using' statement, which ensures that resources are released when the block is exited.
            context.Courses.Add(course);
            await context.SaveChangesAsync();
            Course newCourse = await context.Courses.SingleAsync(c => c.Id == course.Id);

            return newCourse;
        }

        public async Task<Course> UpdateAsync(int id, string newName, Course.Types newType)
        {
            using var context = new AppDbContext(); // Dispose of the context is handled by the 'using' statement, which ensures that resources are released when the block is exited.
            Course course = await context.Courses.SingleAsync(c => c.Id == id);
            course.Name = newName;
            course.Type = newType;

            await context.SaveChangesAsync();
            return course;
        }

        public async Task DeleteAsync(Course course)
        {
            using var context = new AppDbContext();
            context.Remove(await context.Courses.SingleAsync(c => course.Id == c.Id));
            await context.SaveChangesAsync();
        }

        public async Task EnrollNewTraineeAsync(Trainee trainee, int courseId)
        {
            using var context = new AppDbContext();
            Course course = await context.Courses
                .SingleAsync(c => c.Id == courseId);
            trainee.Courses.Add(course);
            context.Trainees.Add(trainee);
            await context.SaveChangesAsync();
        }
    }
}
