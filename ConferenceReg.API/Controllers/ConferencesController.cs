using ConferenceReg.API.Dto;
using ConferenceReg.Domain.Model;
using ConferenceReg.Infrastructure.Repository;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceReg.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConferencesController : ControllerBase
{
    private readonly ConferenceRepository _repository;

    public ConferencesController(ConferenceRepository repository)
    {
        _repository = repository;
    }

    // GET api/conferences?openOnly=true
    [HttpGet]
    public async Task<ActionResult<List<ConferenceDto>>> GetAll([FromQuery] bool openOnly = false)
    {
        List<Conference> conferences = openOnly
            ? await _repository.GetWithOpenRegistrationAsync()
            : await _repository.GetAllAsync();
        return conferences.Select(c => c.ToDto()).ToList();
    }

    // GET api/conferences/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ConferenceDto>> GetById(Guid id)
    {
        var conference = await _repository.GetByIdAsync(id);
        if (conference == null)
        {
            return NotFound();
        }
        return conference.ToDto();
    }

    // POST api/conferences
    [HttpPost]
    public async Task<ActionResult<ConferenceDto>> Create(ConferenceDto dto)
    {
        if (dto.EndDate < dto.StartDate)
        {
            return BadRequest("Дата окончания не может быть раньше даты начала");
        }
        if (await _repository.GetByNameAsync(dto.Name) != null)
        {
            return Conflict("Конференция с таким названием уже существует");
        }

        var conference = dto.ToEntity();
        conference.Id = Guid.Empty;
        await _repository.AddAsync(conference);

        return CreatedAtAction(nameof(GetById), new { id = conference.Id }, conference.ToDto());
    }

    // PUT api/conferences/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, ConferenceDto dto)
    {
        if (dto.Id != Guid.Empty && dto.Id != id)
        {
            return BadRequest("Идентификатор в адресе и в теле запроса не совпадает");
        }
        if (dto.EndDate < dto.StartDate)
        {
            return BadRequest("Дата окончания не может быть раньше даты начала");
        }
        if (await _repository.GetByIdAsync(id) == null)
        {
            return NotFound();
        }
        var sameName = await _repository.GetByNameAsync(dto.Name);
        if (sameName != null && sameName.Id != id)
        {
            return Conflict("Конференция с таким названием уже существует");
        }

        var conference = dto.ToEntity();
        conference.Id = id;
        await _repository.UpdateAsync(conference);

        return NoContent();
    }

    // DELETE api/conferences/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (await _repository.GetByIdAsync(id) == null)
        {
            return NotFound();
        }
        await _repository.DeleteAsync(id);
        return NoContent();
    }
}
