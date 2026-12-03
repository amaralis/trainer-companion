using Microsoft.EntityFrameworkCore;
using trainer_companion.Database;
using trainer_companion.Models;

namespace trainer_companion.Repositories.Institutions
{
    internal class InstitutionRepository
    {
        public async Task<List<Institution>> GetAllInstitutionsAsync()
        {
            // Implementation for fetching institutions
            using var ctx = new AppDbContext();

            return await ctx.Institutions.ToListAsync();
        }

        public async Task SaveInstitutionAsync(Institution Institution)
        {
            using var context = new AppDbContext(); // Dispose of the context is handled by the 'using' statement, which ensures that resources are released when the block is exited.
            context.Institutions.Add(Institution);
            await context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Course>> GetCoursesByInstitutionIdAsync(int institutionId)
        {
            using var context = new AppDbContext();
            var institution = await context.Institutions
                .Include(i => i.Courses)
                .SingleAsync(i => i.Id == institutionId);
            
            Thread.Sleep(2000); // Simulate a delay for demonstration purposes. In a real application, this would be replaced with actual data fetching logic.
            return institution.Courses;
        }
    }
}
