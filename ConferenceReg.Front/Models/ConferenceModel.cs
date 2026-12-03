using System.ComponentModel.DataAnnotations;

namespace ConferenceReg.Front.Models;

public class ConferenceModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Укажите название конференции")]
    [StringLength(300, ErrorMessage = "Название не длиннее 300 символов")]
    public string Name { get; set; } = String.Empty;

    [StringLength(2000)]
    public string Description { get; set; } = String.Empty;

    public DateTime StartDate { get; set; } = DateTime.Today;
    public DateTime EndDate { get; set; } = DateTime.Today.AddDays(1);

    [StringLength(300)]
    public string Place { get; set; } = String.Empty;

    public ConferenceStatus Status { get; set; }
}
