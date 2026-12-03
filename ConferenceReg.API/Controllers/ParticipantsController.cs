using ConferenceReg.API.Dto;
using ConferenceReg.Infrastructure.Repository;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceReg.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ParticipantsController : ControllerBase
{
    private readonly ParticipantRepository _repository;

    public ParticipantsController(ParticipantRepository repository)
    {
        _repository = repository;
    }

    // GET api/participants
    [HttpGet]
    public async Task<ActionResult<List<ParticipantDto>>> GetAll()
    {
        var participants = await _repository.GetAllAsync();
        return participants.Select(p => p.ToDto()).ToList();
    }

    // GET api/participants/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ParticipantDto>> GetById(Guid id)
    {
        var participant = await _repository.GetByIdAsync(id);
        if (participant == null)
        {
            return NotFound();
        }
        return participant.ToDto();
    }

    // POST api/participants
    [HttpPost]
    public async Task<ActionResult<ParticipantDto>> Create(ParticipantDto dto)
    {
        if (await _repository.GetByEmailAsync(dto.Email) != null)
        {
            return Conflict("Участник с такой электронной почтой уже существует");
        }

        var participant = dto.ToEntity();
        participant.Id = Guid.Empty;
        await _repository.AddAsync(participant);

        return CreatedAtAction(nameof(GetById), new { id = participant.Id }, participant.ToDto());
    }

    // PUT api/participants/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, ParticipantDto dto)
    {
        if (dto.Id != Guid.Empty && dto.Id != id)
        {
            return BadRequest("Идентификатор в адресе и в теле запроса не совпадает");
        }
        if (await _repository.GetByIdAsync(id) == null)
        {
            return NotFound();
        }
        var sameEmail = await _repository.GetByEmailAsync(dto.Email);
        if (sameEmail != null && sameEmail.Id != id)
        {
            return Conflict("Участник с такой электронной почтой уже существует");
        }

        var participant = dto.ToEntity();
        participant.Id = id;
        await _repository.UpdateAsync(participant);

        return NoContent();
    }

    // DELETE api/participants/{id}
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
