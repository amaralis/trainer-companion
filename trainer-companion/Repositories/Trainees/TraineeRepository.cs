using Microsoft.EntityFrameworkCore;
using trainer_companion.Database;
using trainer_companion.Models;

namespace trainer_companion.Repositories.Trainees
{
    internal class TraineeRepository
    {
        public async Task<List<Trainee>> GetAllTraineesAsync()
        {
            using var context = new AppDbContext();

            return await context.Trainees.ToListAsync();
        }

        public async Task<List<Trainee>> GetByCourseIdAsync(int courseId)
        {
            using var context = new AppDbContext();

            return await context.Trainees
                .Where(t => t.Courses.Any(c => c.Id == courseId))
                .ToListAsync();
        }

        public async Task<Trainee> GetById(int traineeId)
        {
            using var context = new AppDbContext();

            return await context.Trainees
                .SingleAsync(t => t.Id == traineeId);
        }
    }
}
