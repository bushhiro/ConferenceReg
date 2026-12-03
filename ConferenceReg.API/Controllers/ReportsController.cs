using ConferenceReg.API.Dto;
using ConferenceReg.Infrastructure.Repository;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceReg.API.Controllers;

/// <summary>
/// Доклады доступны только для чтения (режим чтения для содокладчиков).
/// Создание, изменение и удаление докладов выполняется через RegistrationsController.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly ReportRepository _repository;

    public ReportsController(ReportRepository repository)
    {
        _repository = repository;
    }

    // GET api/reports
    [HttpGet]
    public async Task<ActionResult<List<ReportDto>>> GetAll()
    {
        var reports = await _repository.GetAllAsync();
        return reports.Select(r => r.ToDto()).ToList();
    }

    // GET api/reports/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ReportDto>> GetById(Guid id)
    {
        var report = await _repository.GetByIdAsync(id);
        if (report == null)
        {
            return NotFound();
        }
        return report.ToDto();
    }

    // GET api/reports/by-coauthor/{participantId}
    [HttpGet("by-coauthor/{participantId:guid}")]
    public async Task<ActionResult<List<ReportDto>>> GetByCoAuthor(Guid participantId)
    {
        var reports = await _repository.GetByCoAuthorAsync(participantId);
        return reports.Select(r => r.ToDto()).ToList();
    }
}
