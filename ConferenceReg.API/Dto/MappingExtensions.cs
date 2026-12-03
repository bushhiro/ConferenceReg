using ConferenceReg.Domain.Model;

namespace ConferenceReg.API.Dto;

public static class MappingExtensions
{
    public static ConferenceDto ToDto(this Conference c)
    {
        return new ConferenceDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            StartDate = c.StartDate,
            EndDate = c.EndDate,
            Place = c.Place,
            Status = c.Status
        };
    }

    public static Conference ToEntity(this ConferenceDto d)
    {
        return new Conference
        {
            Id = d.Id,
            Name = d.Name,
            Description = d.Description,
            StartDate = d.StartDate,
            EndDate = d.EndDate,
            Place = d.Place,
            Status = d.Status
        };
    }

    public static ParticipantDto ToDto(this Participant p)
    {
        return new ParticipantDto
        {
            Id = p.Id,
            FullName = p.FullName,
            Workplace = p.Workplace,
            AcademicDegree = p.AcademicDegree,
            AcademicTitle = p.AcademicTitle,
            Email = p.Email,
            Phone = p.Phone
        };
    }

    public static Participant ToEntity(this ParticipantDto d)
    {
        return new Participant
        {
            Id = d.Id,
            FullName = d.FullName,
            Workplace = d.Workplace,
            AcademicDegree = d.AcademicDegree,
            AcademicTitle = d.AcademicTitle,
            Email = d.Email,
            Phone = d.Phone
        };
    }

    public static ReportDto ToDto(this Report r)
    {
        return new ReportDto
        {
            Id = r.Id,
            RegistrationId = r.RegistrationId,
            Title = r.Title,
            Annotation = r.Annotation,
            ConferenceName = r.Registration?.Conference?.Name ?? String.Empty,
            SpeakerName = r.Registration?.Participant?.FullName ?? String.Empty,
            CoAuthors = r.CoAuthors.Select(c => new CoAuthorDto
            {
                Id = c.Id,
                ParticipantId = c.ParticipantId,
                FullName = c.Participant?.FullName ?? String.Empty
            }).ToList()
        };
    }

    public static RegistrationDto ToDto(this Registration r)
    {
        return new RegistrationDto
        {
            Id = r.Id,
            ConferenceId = r.ConferenceId,
            ConferenceName = r.Conference?.Name ?? String.Empty,
            ParticipantId = r.ParticipantId,
            ParticipantName = r.Participant?.FullName ?? String.Empty,
            Role = r.Role,
            RegisteredAt = r.RegisteredAt,
            Report = r.Report?.ToDto()
        };
    }
}
