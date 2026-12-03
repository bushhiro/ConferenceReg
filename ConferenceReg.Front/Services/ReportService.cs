using ConferenceReg.Front.Models;

namespace ConferenceReg.Front.Services;

// Доклады доступны только для чтения
public class ReportService : ApiServiceBase
{
    public ReportService(HttpClient http) : base(http)
    {
    }

    // GET api/reports
    public async Task<List<ReportModel>> GetAllAsync()
    {
        return await HttpGetAsync<List<ReportModel>>("api/reports") ?? new List<ReportModel>();
    }

    // GET api/reports/{id}
    public Task<ReportModel?> GetByIdAsync(Guid id)
    {
        return HttpGetAsync<ReportModel>($"api/reports/{id}");
    }

    // GET api/reports/by-coauthor/{participantId}
    public async Task<List<ReportModel>> GetByCoAuthorAsync(Guid participantId)
    {
        return await HttpGetAsync<List<ReportModel>>($"api/reports/by-coauthor/{participantId}")
            ?? new List<ReportModel>();
    }
}
