using Microsoft.EntityFrameworkCore;
using trainer_companion.Models;

namespace trainer_companion.Repositories.Institutions
{
    internal class InstitutionRepository
    {
        public async Task<List<Institution>> GetAllInstitutionsAsync()
        {
            // Implementation for fetching institutions
            using var ctx = new Database.AppDbContext();

            return await ctx.Institutions.ToListAsync();
        }
    }
}
