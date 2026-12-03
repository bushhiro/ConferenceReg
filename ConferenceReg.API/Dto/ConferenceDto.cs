using System.ComponentModel.DataAnnotations;
using ConferenceReg.Domain.Model;

namespace ConferenceReg.API.Dto;

public class ConferenceDto
{
    public Guid Id { get; set; }

    [Required, StringLength(300)]
    public string Name { get; set; } = String.Empty;

    [StringLength(2000)]
    public string Description { get; set; } = String.Empty;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    [StringLength(300)]
    public string Place { get; set; } = String.Empty;

    public ConferenceStatus Status { get; set; }
}
