namespace ConferenceReg.Domain.Model;

public class Conference
{
    public Guid Id { get; set; }
    public string Name { get; set; } = String.Empty;
    public string Description { get; set; } = String.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Place { get; set; } = String.Empty;
    public ConferenceStatus Status { get; set; }

    public List<Registration> Registrations { get; set; } = new List<Registration>();

    public bool IsRegistrationOpen
    {
        get { return Status == ConferenceStatus.RegistrationOpen; }
    }
}
