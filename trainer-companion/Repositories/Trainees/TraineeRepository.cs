using Microsoft.EntityFrameworkCore;
using trainer_companion.Models;

namespace trainer_companion.Repositories.Trainees
{
    internal class TraineeRepository
    {
        public async Task<List<Trainee>> GetAllTraineesAsync()
        {
            using var context = new Database.AppDbContext();

            return await context.Trainees.ToListAsync();
        }

        public async Task<List<Trainee>> GetByCourseIdAsync(int courseId)
        {
            using var context = new Database.AppDbContext();

            return await context.Trainees
                .Include(t => t.Courses)
                .Where(c => c.Id == courseId)
                .ToListAsync();
        }

        public async Task EnrollTraineeAsync(Trainee trainee, int courseId)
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
