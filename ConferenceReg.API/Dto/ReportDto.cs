using System.ComponentModel.DataAnnotations;

namespace ConferenceReg.API.Dto;

public class ReportDto
{
    public Guid Id { get; set; }
    public Guid RegistrationId { get; set; }

    [Required, StringLength(500)]
    public string Title { get; set; } = String.Empty;

    [StringLength(4000)]
    public string Annotation { get; set; } = String.Empty;

    // Только для чтения
    public string ConferenceName { get; set; } = String.Empty;
    public string SpeakerName { get; set; } = String.Empty;

    public List<CoAuthorDto> CoAuthors { get; set; } = new List<CoAuthorDto>();
}
