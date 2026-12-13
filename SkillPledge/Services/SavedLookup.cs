using Microsoft.EntityFrameworkCore;
using SkillPledge.Data;

namespace SkillPledge.Services;

// The ids of the projects the current user saved, loaded once per request (for the heart on every card)
public class SavedLookup(ApplicationDbContext context)
{
    private HashSet<int>? _ids;

    public async Task<bool> IsSavedAsync(string? userId, int projectId)
    {
        if (string.IsNullOrEmpty(userId))
        {
            return false;
        }

        _ids ??= (await context.SavedProjects
            .Where(s => s.UserId == userId)
            .Select(s => s.ProjectId)
            .ToListAsync()).ToHashSet();

        return _ids.Contains(projectId);
    }
}
