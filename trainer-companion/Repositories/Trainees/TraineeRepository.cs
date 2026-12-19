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
                .Where(t => t.Courses.Any(c => c.Id == courseId))
                .ToListAsync();
        }
    }
}
