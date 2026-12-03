namespace ConferenceReg.Domain.Model;

/// <summary>Статус конференции.</summary>
public enum ConferenceStatus
{
    Draft = 0,
    RegistrationOpen = 1,
    RegistrationClosed = 2,
    Finished = 3
}
