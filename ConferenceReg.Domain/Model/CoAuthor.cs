namespace ConferenceReg.Domain.Model;

public class CoAuthor
{
    public Guid Id { get; set; }

    public Guid ReportId { get; set; }
    public Report Report { get; set; } = null!;

    public Guid ParticipantId { get; set; }
    public Participant Participant { get; set; } = null!;
}
