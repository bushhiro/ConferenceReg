namespace ConferenceReg.API.Dto;

public class CoAuthorDto
{
    public Guid Id { get; set; }

    // При создании и изменении доклада указывается только ParticipantId
    public Guid ParticipantId { get; set; }

    // Только для чтения: заполняется при выдаче данных
    public string FullName { get; set; } = String.Empty;
}
