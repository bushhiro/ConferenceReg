using ConferenceReg.API.Dto;
using ConferenceReg.Domain.Model;
using ConferenceReg.Infrastructure.Repository;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceReg.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RegistrationsController : ControllerBase
{
    private readonly RegistrationRepository _registrations;
    private readonly ConferenceRepository _conferences;
    private readonly ParticipantRepository _participants;

    public RegistrationsController(
        RegistrationRepository registrations,
        ConferenceRepository conferences,
        ParticipantRepository participants)
    {
        _registrations = registrations;
        _conferences = conferences;
        _participants = participants;
    }

    // GET api/registrations?conferenceId=...&participantId=...
    [HttpGet]
    public async Task<ActionResult<List<RegistrationDto>>> GetAll(
        [FromQuery] Guid? conferenceId, [FromQuery] Guid? participantId)
    {
        List<Registration> registrations;
        if (conferenceId.HasValue)
        {
            registrations = await _registrations.GetByConferenceAsync(conferenceId.Value);
        }
        else if (participantId.HasValue)
        {
            registrations = await _registrations.GetByParticipantAsync(participantId.Value);
        }
        else
        {
            registrations = await _registrations.GetAllAsync();
        }
        return registrations.Select(r => r.ToDto()).ToList();
    }

    // GET api/registrations/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RegistrationDto>> GetById(Guid id)
    {
        var registration = await _registrations.GetByIdAsync(id);
        if (registration == null)
        {
            return NotFound();
        }
        return registration.ToDto();
    }

    // POST api/registrations
    [HttpPost]
    public async Task<ActionResult<RegistrationDto>> Create(RegistrationDto dto)
    {
        var conference = await _conferences.GetByIdAsync(dto.ConferenceId);
        if (conference == null)
        {
            return NotFound("Конференция не найдена");
        }
        if (!conference.IsRegistrationOpen)
        {
            return BadRequest("Регистрация на конференцию закрыта");
        }
        if (await _participants.GetByIdAsync(dto.ParticipantId) == null)
        {
            return NotFound("Участник не найден");
        }
        if (await _registrations.ExistsAsync(dto.ConferenceId, dto.ParticipantId))
        {
            return Conflict("Участник уже зарегистрирован на эту конференцию");
        }
        var error = await ValidateReportAsync(dto.Role, dto.Report, dto.ParticipantId);
        if (error != null)
        {
            return BadRequest(error);
        }

        var registration = new Registration
        {
            ConferenceId = dto.ConferenceId,
            ParticipantId = dto.ParticipantId,
            Role = dto.Role,
            RegisteredAt = DateTime.UtcNow
        };
        if (dto.Role == RegistrationRole.Speaker)
        {
            registration.Report = BuildReport(dto.Report!, null, Guid.Empty);
        }
        await _registrations.AddAsync(registration);

        var created = await _registrations.GetByIdAsync(registration.Id);
        return CreatedAtAction(nameof(GetById), new { id = registration.Id }, created!.ToDto());
    }

    // PUT api/registrations/{id}
    // Конференцию и участника изменить нельзя: меняются роль, доклад и содокладчики
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, RegistrationDto dto)
    {
        var existing = await _registrations.GetByIdAsync(id);
        if (existing == null)
        {
            return NotFound();
        }
        var error = await ValidateReportAsync(dto.Role, dto.Report, existing.ParticipantId);
        if (error != null)
        {
            return BadRequest(error);
        }

        // Ключи и дата регистрации берутся из существующей записи
        var registration = new Registration
        {
            Id = existing.Id,
            ConferenceId = existing.ConferenceId,
            ParticipantId = existing.ParticipantId,
            RegisteredAt = existing.RegisteredAt,
            Role = dto.Role
        };
        if (dto.Role == RegistrationRole.Speaker)
        {
            registration.Report = BuildReport(dto.Report!, existing.Report, existing.Id);
        }
        await _registrations.UpdateAsync(registration);

        return NoContent();
    }

    // DELETE api/registrations/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (await _registrations.GetByIdAsync(id) == null)
        {
            return NotFound();
        }
        await _registrations.DeleteAsync(id);
        return NoContent();
    }

    // Проверка доклада и списка содокладчиков; возвращает текст ошибки или null
    private async Task<string?> ValidateReportAsync(
        RegistrationRole role, ReportDto? report, Guid speakerId)
    {
        if (role == RegistrationRole.Listener)
        {
            return report == null ? null : "Слушатель не может иметь доклад";
        }
        if (report == null || String.IsNullOrWhiteSpace(report.Title))
        {
            return "Для докладчика необходимо указать название доклада";
        }

        var ids = report.CoAuthors.Select(c => c.ParticipantId).ToList();
        if (ids.Distinct().Count() != ids.Count)
        {
            return "Содокладчики в списке повторяются";
        }
        if (ids.Contains(speakerId))
        {
            return "Докладчик не может быть содокладчиком собственного доклада";
        }
        foreach (var participantId in ids)
        {
            if (await _participants.GetByIdAsync(participantId) == null)
            {
                return $"Содокладчик {participantId} не найден";
            }
        }
        return null;
    }

    // Создание доклада из DTO; для существующих содокладчиков сохраняются ключи
    private static Report BuildReport(ReportDto dto, Report? existing, Guid registrationId)
    {
        var report = new Report
        {
            Id = existing?.Id ?? Guid.Empty,
            RegistrationId = registrationId,
            Title = dto.Title,
            Annotation = dto.Annotation
        };
        foreach (var coAuthorDto in dto.CoAuthors)
        {
            var existCoAuthor = existing?.CoAuthors
                .FirstOrDefault(c => c.ParticipantId == coAuthorDto.ParticipantId);
            report.AddCoAuthor(new CoAuthor
            {
                Id = existCoAuthor?.Id ?? Guid.Empty,
                ReportId = existCoAuthor?.ReportId ?? Guid.Empty,
                ParticipantId = coAuthorDto.ParticipantId
            });
        }
        return report;
    }
}
