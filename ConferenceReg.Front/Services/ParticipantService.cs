using ConferenceReg.Front.Models;

namespace ConferenceReg.Front.Services;

public class ParticipantService : ApiServiceBase
{
    public ParticipantService(HttpClient http) : base(http)
    {
    }

    // GET api/participants
    public async Task<List<ParticipantModel>> GetAllAsync()
    {
        return await HttpGetAsync<List<ParticipantModel>>("api/participants")
            ?? new List<ParticipantModel>();
    }

    // GET api/participants/{id}
    public Task<ParticipantModel?> GetByIdAsync(Guid id)
    {
        return HttpGetAsync<ParticipantModel>($"api/participants/{id}");
    }

    // POST api/participants
    public Task<ParticipantModel?> CreateAsync(ParticipantModel model)
    {
        return HttpPostAsync<ParticipantModel>("api/participants", model);
    }

    // PUT api/participants/{id}
    public Task UpdateAsync(Guid id, ParticipantModel model)
    {
        return HttpPutAsync($"api/participants/{id}", model);
    }

    // DELETE api/participants/{id}
    public Task DeleteAsync(Guid id)
    {
        return HttpDeleteAsync($"api/participants/{id}");
    }
}
