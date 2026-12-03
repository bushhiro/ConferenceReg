using ConferenceReg.Domain.Model;
using ConferenceReg.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ConferenceReg.Infrastructure.Repository;

public class ConferenceRepository
{
    private readonly Context _context;

    public Context UnitOfWork
    {
        get { return _context; }
    }

    public ConferenceRepository(Context context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    // Read
    public async Task<List<Conference>> GetAllAsync()
    {
        return await _context.Conferences.OrderBy(c => c.StartDate).ToListAsync();
    }

    public async Task<List<Conference>> GetWithOpenRegistrationAsync()
    {
        return await _context.Conferences
            .Where(c => c.Status == ConferenceStatus.RegistrationOpen)
            .OrderBy(c => c.StartDate)
            .ToListAsync();
    }

    public async Task<Conference?> GetByIdAsync(Guid id)
    {
        return await _context.Conferences
            .Where(c => c.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<Conference?> GetByNameAsync(string name)
    {
        return await _context.Conferences
            .Where(c => c.Name == name)
            .FirstOrDefaultAsync();
    }

    // Create
    public async Task AddAsync(Conference conference)
    {
        await _context.Conferences.AddAsync(conference);
        await _context.SaveChangesAsync();
    }

    // Update
    public async Task UpdateAsync(Conference conference)
    {
        var existConference = await _context.Conferences.FindAsync(conference.Id);
        if (existConference != null)
        {
            _context.Entry(existConference).CurrentValues.SetValues(conference);
            await _context.SaveChangesAsync();
        }
    }

    // Delete
    public async Task DeleteAsync(Guid id)
    {
        Conference? conference = await _context.Conferences.FindAsync(id);
        if (conference != null)
        {
            _context.Remove(conference);
            await _context.SaveChangesAsync();
        }
    }

    public void ChangeTrackerClear()
    {
        _context.ChangeTracker.Clear();
    }
}
