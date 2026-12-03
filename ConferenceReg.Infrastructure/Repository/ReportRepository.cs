using ConferenceReg.Domain.Model;
using ConferenceReg.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ConferenceReg.Infrastructure.Repository;

/// <summary>
/// Репозиторий только для чтения: доклады создаются и изменяются
/// через RegistrationRepository, а содокладчики видят их в режиме чтения.
/// </summary>
public class ReportRepository
{
    private readonly Context _context;

    public Context UnitOfWork
    {
        get { return _context; }
    }

    public ReportRepository(Context context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<List<Report>> GetAllAsync()
    {
        return await _context.Reports
            .Include(r => r.Registration)
                .ThenInclude(reg => reg.Participant)
            .Include(r => r.Registration)
                .ThenInclude(reg => reg.Conference)
            .OrderBy(r => r.Title)
            .ToListAsync();
    }

    public async Task<Report?> GetByIdAsync(Guid id)
    {
        return await _context.Reports
            .Where(r => r.Id == id)
            .Include(r => r.Registration)
                .ThenInclude(reg => reg.Participant)
            .Include(r => r.Registration)
                .ThenInclude(reg => reg.Conference)
            .Include(r => r.CoAuthors)
                .ThenInclude(c => c.Participant)
            .FirstOrDefaultAsync();
    }

    // Доклады, в которых участник указан содокладчиком
    public async Task<List<Report>> GetByCoAuthorAsync(Guid participantId)
    {
        return await _context.Reports
            .Where(r => r.CoAuthors.Any(c => c.ParticipantId == participantId))
            .Include(r => r.Registration)
                .ThenInclude(reg => reg.Participant)
            .Include(r => r.Registration)
                .ThenInclude(reg => reg.Conference)
            .OrderBy(r => r.Title)
            .ToListAsync();
    }

    public void ChangeTrackerClear()
    {
        _context.ChangeTracker.Clear();
    }
}
