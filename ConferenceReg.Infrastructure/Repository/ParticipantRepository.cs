using ConferenceReg.Domain.Model;
using ConferenceReg.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ConferenceReg.Infrastructure.Repository;

public class ParticipantRepository
{
    private readonly Context _context;

    public Context UnitOfWork
    {
        get { return _context; }
    }

    public ParticipantRepository(Context context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    // Read
    public async Task<List<Participant>> GetAllAsync()
    {
        return await _context.Participants.OrderBy(p => p.FullName).ToListAsync();
    }

    public async Task<Participant?> GetByIdAsync(Guid id)
    {
        return await _context.Participants
            .Where(p => p.Id == id)
            .Include(p => p.Registrations)
            .FirstOrDefaultAsync();
    }

    public async Task<Participant?> GetByEmailAsync(string email)
    {
        return await _context.Participants
            .Where(p => p.Email == email)
            .FirstOrDefaultAsync();
    }

    // Create
    public async Task AddAsync(Participant participant)
    {
        await _context.Participants.AddAsync(participant);
        await _context.SaveChangesAsync();
    }

    // Update
    public async Task UpdateAsync(Participant participant)
    {
        var existParticipant = await _context.Participants.FindAsync(participant.Id);
        if (existParticipant != null)
        {
            _context.Entry(existParticipant).CurrentValues.SetValues(participant);
            await _context.SaveChangesAsync();
        }
    }

    // Delete
    public async Task DeleteAsync(Guid id)
    {
        Participant? participant = await _context.Participants.FindAsync(id);
        if (participant != null)
        {
            // Связь CoAuthor -> Participant не каскадная, поэтому записи удаляем вручную
            var coAuthors = await _context.CoAuthors
                .Where(c => c.ParticipantId == id)
                .ToListAsync();
            _context.CoAuthors.RemoveRange(coAuthors);

            _context.Remove(participant);
            await _context.SaveChangesAsync();
        }
    }

    public void ChangeTrackerClear()
    {
        _context.ChangeTracker.Clear();
    }
}
