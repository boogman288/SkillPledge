using Microsoft.EntityFrameworkCore;
using SkillPledge.Data;
using SkillPledge.Models;

namespace SkillPledge.Services;

// Number of open help requests for the logged-in student (badge in the menu), once per request
public class HelpRequestInbox(ApplicationDbContext context)
{
    private int? _count;

    public async Task<int> PendingCountAsync(string? userId)
    {
        if (string.IsNullOrEmpty(userId))
        {
            return 0;
        }

        _count ??= await context.HelpRequests
            .CountAsync(r => r.ToUserId == userId && r.Status == HelpRequestStatus.Pending);
        return _count.Value;
    }
}
