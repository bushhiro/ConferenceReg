using ConferenceReg.Domain.Model;
using ConferenceReg.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ConferenceReg.Infrastructure.Repository;

/// <summary>
/// Регистрация является корнем агрегата: вместе с ней
/// сохраняются доклад (Report) и его содокладчики (CoAuthor).
/// </summary>
public class RegistrationRepository
{
    private readonly Context _context;

    public Context UnitOfWork
    {
        get { return _context; }
    }

    public RegistrationRepository(Context context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    // Read
    public async Task<List<Registration>> GetAllAsync()
    {
        return await _context.Registrations
            .Include(r => r.Conference)
            .Include(r => r.Participant)
            .Include(r => r.Report)
            .OrderByDescending(r => r.RegisteredAt)
            .ToListAsync();
    }

    public async Task<List<Registration>> GetByConferenceAsync(Guid conferenceId)
    {
        return await _context.Registrations
            .Where(r => r.ConferenceId == conferenceId)
            .Include(r => r.Conference)
            .Include(r => r.Participant)
            .Include(r => r.Report)
            .OrderBy(r => r.Participant.FullName)
            .ToListAsync();
    }

    public async Task<List<Registration>> GetByParticipantAsync(Guid participantId)
    {
        return await _context.Registrations
            .Where(r => r.ParticipantId == participantId)
            .Include(r => r.Conference)
            .Include(r => r.Participant)
            .Include(r => r.Report)
            .ToListAsync();
    }

    public async Task<Registration?> GetByIdAsync(Guid id)
    {
        return await _context.Registrations
            .Where(r => r.Id == id)
            .Include(r => r.Conference)
            .Include(r => r.Participant)
            .Include(r => r.Report)
                .ThenInclude(rep => rep!.CoAuthors)
                    .ThenInclude(c => c.Participant)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> ExistsAsync(Guid conferenceId, Guid participantId)
    {
        return await _context.Registrations
            .AnyAsync(r => r.ConferenceId == conferenceId && r.ParticipantId == participantId);
    }

    // Create
    public async Task AddAsync(Registration registration)
    {
        await _context.Registrations.AddAsync(registration);
        await _context.SaveChangesAsync();
    }

    // Update
    public async Task UpdateAsync(Registration registration)
    {
        var existRegistration = await GetByIdAsync(registration.Id);
        if (existRegistration == null)
        {
            return;
        }

        _context.Entry(existRegistration).CurrentValues.SetValues(registration);

        if (registration.Report == null)
        {
            // Роль изменилась на слушателя: доклад (и содокладчики) удаляются
            if (existRegistration.Report != null)
            {
                _context.Remove(existRegistration.Report);
            }
        }
        else if (existRegistration.Report == null)
        {
            existRegistration.Report = registration.Report;
        }
        else
        {
            var existReport = existRegistration.Report;
            _context.Entry(existReport).CurrentValues.SetValues(registration.Report);

            foreach (var coAuthor in registration.Report.CoAuthors)
            {
                var existCoAuthor = existReport.CoAuthors
                    .FirstOrDefault(c => c.Id == coAuthor.Id);
                if (existCoAuthor == null)
                {
                    existReport.CoAuthors.Add(coAuthor);
                }
                else
                {
                    _context.Entry(existCoAuthor).CurrentValues.SetValues(coAuthor);
                }
            }

            foreach (var existCoAuthor in existReport.CoAuthors.ToList())
            {
                if (!registration.Report.CoAuthors.Any(c => c.Id == existCoAuthor.Id))
                {
                    _context.Remove(existCoAuthor);
                }
            }
        }

        await _context.SaveChangesAsync();
    }

    // Delete
    public async Task DeleteAsync(Guid id)
    {
        Registration? registration = await _context.Registrations.FindAsync(id);
        if (registration != null)
        {
            _context.Remove(registration);
            await _context.SaveChangesAsync();
        }
    }

    public void ChangeTrackerClear()
    {
        _context.ChangeTracker.Clear();
    }
}
