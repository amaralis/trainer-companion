using trainer_companion.Database;
using trainer_companion.Models;

namespace trainer_companion.Repositories.Notes
{
    class NoteRepository
    {
        public async Task SaveNoteAsync(Note note)
        {
            using var context = new AppDbContext(); // Dispose of the context is handled by the 'using' statement, which ensures that resources are released when the block is exited.
            context.Notes.Add(note);
            await context.SaveChangesAsync();
        }
    }
}
