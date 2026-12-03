namespace ConferenceReg.Domain.Model;

public class Registration
{
    public Guid Id { get; set; }
    public RegistrationRole Role { get; set; }
    public DateTime RegisteredAt { get; set; }

    public Guid ConferenceId { get; set; }
    public Conference Conference { get; set; } = null!;

    public Guid ParticipantId { get; set; }
    public Participant Participant { get; set; } = null!;

    // Доклад есть только у регистраций с ролью Speaker
    public Report? Report { get; set; }
}
