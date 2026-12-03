using ConferenceReg.Front.Models;

namespace ConferenceReg.Front.Services;

public class RegistrationService : ApiServiceBase
{
    public RegistrationService(HttpClient http) : base(http)
    {
    }

    // GET api/registrations[?conferenceId=...|?participantId=...]
    public async Task<List<RegistrationModel>> GetAllAsync(Guid? conferenceId = null, Guid? participantId = null)
    {
        var url = "api/registrations";
        if (conferenceId.HasValue)
        {
            url += $"?conferenceId={conferenceId.Value}";
        }
        else if (participantId.HasValue)
        {
            url += $"?participantId={participantId.Value}";
        }
        return await HttpGetAsync<List<RegistrationModel>>(url) ?? new List<RegistrationModel>();
    }

    // GET api/registrations/{id}
    public Task<RegistrationModel?> GetByIdAsync(Guid id)
    {
        return HttpGetAsync<RegistrationModel>($"api/registrations/{id}");
    }

    // POST api/registrations
    public Task<RegistrationModel?> CreateAsync(RegistrationModel model)
    {
        return HttpPostAsync<RegistrationModel>("api/registrations", model);
    }

    // PUT api/registrations/{id}
    public Task UpdateAsync(Guid id, RegistrationModel model)
    {
        return HttpPutAsync($"api/registrations/{id}", model);
    }

    // DELETE api/registrations/{id}
    public Task DeleteAsync(Guid id)
    {
        return HttpDeleteAsync($"api/registrations/{id}");
    }
}
