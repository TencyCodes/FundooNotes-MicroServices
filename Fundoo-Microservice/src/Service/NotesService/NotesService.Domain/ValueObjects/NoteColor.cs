namespace NotesService.Domain.ValueObjects;

// Value Object = no identity, only value meaning
public class NoteColor
{
    public string Value { get; }

    private NoteColor(string value)
    {
        Value = value;
    }

    public static NoteColor Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Color cannot be empty");

        return new NoteColor(value);
    }
}