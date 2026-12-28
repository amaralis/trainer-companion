using trainer_companion.Database;
using trainer_companion.Models;
using Microsoft.EntityFrameworkCore;

namespace trainer_companion.Repositories.Notes
{
    internal class NoteRepository
    {
        public async Task SaveAsync(Note note)
        {
            using var context = new AppDbContext(); // Dispose of the context is handled by the 'using' statement, which ensures that resources are released when the block is exited.
            context.Notes.Add(note);
            await context.SaveChangesAsync();
        }

        public async Task<List<Note>> GetByTraineeIdAsync(int traineeId)
        {
            #if DEBUG
            await Task.Delay(3000);
            #endif

            using var context = new AppDbContext();
            return await context.Notes
                .Where(n => n.TraineeId == traineeId)
                .ToListAsync();
        }
    }
}
