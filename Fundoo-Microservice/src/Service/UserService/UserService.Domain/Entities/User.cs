using UserService.Domain.Common;

namespace UserService.Domain.Entities;

public class User : BaseEntity
{
    //setting the set as Private so :-
    //Only the User class itself can modify 
    //External code cannot directly change it
    //Encapsulation (DDD principle)
    public string? FirstName { get; private set; }
    public string? LastName { get; private set; }

    public string? Email { get; private set; }

    public string? PasswordHash {get; private set;}

    public bool IsActive { get; private set; } = true;

    //constructor
    public User(string firstName, string lastName, string email, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email cannot be empty");

        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PasswordHash = passwordHash;
    }
    //Domain Behaviour
    public void Deactivate()
    {
        IsActive = false;
    }

    public string GetFullName()
    {
        return $"{FirstName} {LastName}".Trim();
    }
}