namespace ConferenceReg.Front.Models;

public class RegistrationModel
{
    public Guid Id { get; set; }
    public Guid ConferenceId { get; set; }
    public Guid ParticipantId { get; set; }
    public RegistrationRole Role { get; set; }

    public string ConferenceName { get; set; } = String.Empty;
    public string ParticipantName { get; set; } = String.Empty;
    public DateTime RegisteredAt { get; set; }

    public ReportModel? Report { get; set; }
}

public class ReportModel
{
    public Guid Id { get; set; }
    public Guid RegistrationId { get; set; }
    public string Title { get; set; } = String.Empty;
    public string Annotation { get; set; } = String.Empty;

    public string ConferenceName { get; set; } = String.Empty;
    public string SpeakerName { get; set; } = String.Empty;

    public List<CoAuthorModel> CoAuthors { get; set; } = new List<CoAuthorModel>();
}

public class CoAuthorModel
{
    public Guid Id { get; set; }
    public Guid ParticipantId { get; set; }
    public string FullName { get; set; } = String.Empty;
}
