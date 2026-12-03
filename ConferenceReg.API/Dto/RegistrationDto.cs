using ConferenceReg.Domain.Model;

namespace ConferenceReg.API.Dto;

public class RegistrationDto
{
    public Guid Id { get; set; }

    public Guid ConferenceId { get; set; }
    public Guid ParticipantId { get; set; }

    public RegistrationRole Role { get; set; }

    // Только для чтения
    public string ConferenceName { get; set; } = String.Empty;
    public string ParticipantName { get; set; } = String.Empty;
    public DateTime RegisteredAt { get; set; }

    // Заполняется только для роли Speaker
    public ReportDto? Report { get; set; }
}
