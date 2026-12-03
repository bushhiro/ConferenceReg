namespace ConferenceReg.Front.Models;

public enum ConferenceStatus
{
    Draft,
    RegistrationOpen,
    RegistrationClosed,
    Finished
}

public enum RegistrationRole
{
    Listener,
    Speaker
}

// Русские названия значений перечислений для отображения в интерфейсе
public static class Display
{
    public static string Status(ConferenceStatus status)
    {
        return status switch
        {
            ConferenceStatus.Draft => "Черновик",
            ConferenceStatus.RegistrationOpen => "Регистрация открыта",
            ConferenceStatus.RegistrationClosed => "Регистрация закрыта",
            ConferenceStatus.Finished => "Завершена",
            _ => status.ToString()
        };
    }

    public static string Role(RegistrationRole role)
    {
        return role == RegistrationRole.Speaker ? "Докладчик" : "Слушатель";
    }
}
