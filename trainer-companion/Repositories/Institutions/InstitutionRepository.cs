using Microsoft.EntityFrameworkCore;
using trainer_companion.Database;
using trainer_companion.dto;
using trainer_companion.Models;

namespace trainer_companion.Repositories.Institutions
{
    internal class InstitutionRepository
    {
        public async Task<List<Institution>> GetAllAsync()
        {
            // Implementation for fetching institutions
            using var ctx = new AppDbContext();

            return await ctx.Institutions.ToListAsync();
        }

        public async Task SaveAsync(Institution Institution)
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
            
            return institution.Courses;
        }

        public async Task<List<InstitutionListItemData>> GetListItemDataAsync()
        {
            using var context = new AppDbContext(); // Dispose of the context is handled by the 'using' statement, which ensures that resources are released when the block is exited.

            return await context.Institutions
                .Select(i => new InstitutionListItemData
                {
                    Id = i.Id,
                    Name = i.Name,
                    Email = i.Email,
                    CourseCount = i.Courses.Count
                })
                .ToListAsync();
        }

        public async Task<InstitutionOverviewData> GetOverviewDataAsync(int iId)
        {
            using var context = new AppDbContext(); // Dispose of the context is handled by the 'using' statement, which ensures that resources are released when the block is exited.
            return await context.Institutions
                .Where(i => i.Id == iId)
                .Select(i => new InstitutionOverviewData
                {
                    Institution = i,
                    CourseCount = i.Courses.Count
                })
                .SingleAsync();
        }
    }
}
