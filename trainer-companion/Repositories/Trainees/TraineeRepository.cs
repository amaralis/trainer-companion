using Microsoft.EntityFrameworkCore;
using trainer_companion.Models;

namespace trainer_companion.Repositories.Trainees
{
    internal class TraineeRepository
    {
        public async Task<List<Trainee>> GetAllTraineesAsync()
        {
            using var ctx = new Database.AppDbContext();

            return await ctx.Trainees.ToListAsync();
        }

        public async Task EnrollTraineeAsync(Trainee trainee, int courseId)
        {
            using var ctx = new Database.AppDbContext();
            Course course = await ctx.Courses
                .SingleAsync(c => c.Id == courseId);
            trainee.Courses.Add(course);
            ctx.Trainees.Add(trainee);
            await ctx.SaveChangesAsync();
        }
    }
}
