namespace ConferenceReg.Domain.Model;

public class Report
{
    public Guid Id { get; set; }
    public string Title { get; set; } = String.Empty;
    public string Annotation { get; set; } = String.Empty;

    public Guid RegistrationId { get; set; }
    public Registration Registration { get; set; } = null!;

    public List<CoAuthor> CoAuthors { get; set; } = new List<CoAuthor>();

    public void AddCoAuthor(CoAuthor coAuthor)
    {
        CoAuthors.Add(coAuthor);
    }

    public void RemoveCoAuthorAt(int index)
    {
        CoAuthors.RemoveAt(index);
    }

    public int CoAuthorCount
    {
        get { return CoAuthors.Count; }
    }
}
