using System.ComponentModel.DataAnnotations;

namespace ConferenceReg.Front.Models;

public class ParticipantModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Укажите ФИО")]
    [StringLength(300)]
    public string FullName { get; set; } = String.Empty;

    [StringLength(300)]
    public string Workplace { get; set; } = String.Empty;

    [StringLength(100)]
    public string AcademicDegree { get; set; } = String.Empty;

    [StringLength(100)]
    public string AcademicTitle { get; set; } = String.Empty;

    [Required(ErrorMessage = "Укажите электронную почту")]
    [EmailAddress(ErrorMessage = "Некорректный адрес электронной почты")]
    public string Email { get; set; } = String.Empty;

    [StringLength(50)]
    public string Phone { get; set; } = String.Empty;
}
