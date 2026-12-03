using System.ComponentModel.DataAnnotations;

namespace ConferenceReg.API.Dto;

public class ParticipantDto
{
    public Guid Id { get; set; }

    [Required, StringLength(300)]
    public string FullName { get; set; } = String.Empty;

    [StringLength(300)]
    public string Workplace { get; set; } = String.Empty;

    [StringLength(100)]
    public string AcademicDegree { get; set; } = String.Empty;

    [StringLength(100)]
    public string AcademicTitle { get; set; } = String.Empty;

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = String.Empty;

    [StringLength(50)]
    public string Phone { get; set; } = String.Empty;
}
