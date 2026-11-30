using Microsoft.EntityFrameworkCore;
using trainer_companion.Models;

namespace trainer_companion.Repositories.Trainees
{
    internal class TraineeRepository
    {
        public async Task<List<Trainee>> GetAllTraineesAsync()
        {
            // Implementation for fetching trainees
            using var ctx = new Database.AppDbContext();

            return await ctx.Trainees.ToListAsync();
        }
    }
}
