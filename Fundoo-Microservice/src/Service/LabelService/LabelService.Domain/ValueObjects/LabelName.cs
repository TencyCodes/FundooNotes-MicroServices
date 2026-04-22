namespace LabelService.Domain.ValueObjects;

// Value Object ensures label name rules are enforced
// Immutable + self-validating
public class LabelName
{
    public string Value { get; }

    private LabelName(string value)
    {
        Value = value;
    }

    public static LabelName Create(string name)
    {
        // Prevent empty or invalid names
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Label name cannot be empty");

        if (name.Length > 50)
            throw new ArgumentException("Label name too long");

        return new LabelName(name.Trim());
    }
}