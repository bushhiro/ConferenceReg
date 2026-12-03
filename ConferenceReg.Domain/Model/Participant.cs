namespace ConferenceReg.Domain.Model;

public class Participant
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = String.Empty;
    public string Workplace { get; set; } = String.Empty;
    public string AcademicDegree { get; set; } = String.Empty;
    public string AcademicTitle { get; set; } = String.Empty;
    public string Email { get; set; } = String.Empty;
    public string Phone { get; set; } = String.Empty;

    public List<Registration> Registrations { get; set; } = new List<Registration>();
    // Доклады, в которых участник указан содокладчиком (через сущность CoAuthor)
    public List<CoAuthor> CoAuthoredReports { get; set; } = new List<CoAuthor>();
}
