using ConferenceReg.Front.Models;

namespace ConferenceReg.Front.Services;

public class ConferenceService : ApiServiceBase
{
    public ConferenceService(HttpClient http) : base(http)
    {
    }

    // GET api/conferences[?openOnly=true]
    public async Task<List<ConferenceModel>> GetAllAsync(bool openOnly = false)
    {
        var url = openOnly ? "api/conferences?openOnly=true" : "api/conferences";
        return await HttpGetAsync<List<ConferenceModel>>(url) ?? new List<ConferenceModel>();
    }

    // GET api/conferences/{id}
    public Task<ConferenceModel?> GetByIdAsync(Guid id)
    {
        return HttpGetAsync<ConferenceModel>($"api/conferences/{id}");
    }

    // POST api/conferences
    public Task<ConferenceModel?> CreateAsync(ConferenceModel model)
    {
        return HttpPostAsync<ConferenceModel>("api/conferences", model);
    }

    // PUT api/conferences/{id}
    public Task UpdateAsync(Guid id, ConferenceModel model)
    {
        return HttpPutAsync($"api/conferences/{id}", model);
    }

    // DELETE api/conferences/{id}
    public Task DeleteAsync(Guid id)
    {
        return HttpDeleteAsync($"api/conferences/{id}");
    }
}
