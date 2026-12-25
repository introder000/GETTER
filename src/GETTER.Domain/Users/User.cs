using GETTER.Domain.Common;
using GETTER.Domain.Common.ValueObjects;

namespace GETTER.Domain.Users;

public sealed class User
{
    public Guid Id { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public Email Email { get; private set; }
    public Phone Phone { get; private set; }

    private User(Guid id, string firstName, string lastName, Email email, Phone phone)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
    }

    public static User Create(string? firstName, string? lastName, Email email, Phone phone)
    {
        return new User(
            Guid.NewGuid(),
            ValidateFirstName(firstName),
            ValidateLastName(lastName),
            email,
            phone);
    }

    public void Edit(string? firstName, string? lastName, Email email, Phone phone)
    {
        FirstName = ValidateFirstName(firstName);
        LastName = ValidateLastName(lastName);
        Email = email;
        Phone = phone;
    }
    private static string ValidateFirstName(string? name)
    {
        name = StringNormalizer.Normalize(name) ?? throw new DomainException(UserErrors.UserFirstNameInvalidCharacters);

        if (name.Length is < 3 or > 50)
            throw new DomainException(UserErrors.UserFirstNameLength);

        if (!name.All(c => char.IsLetterOrDigit(c) || c is ' ' or '-'))
            throw new DomainException(UserErrors.UserFirstNameInvalidCharacters);

        return name;
    }
    private static string ValidateLastName(string? name)
    {
        name = StringNormalizer.Normalize(name) ?? throw new DomainException(UserErrors.UserLastNameInvalidCharacters);

        if (name.Length is < 3 or > 50)
            throw new DomainException(UserErrors.UserLastNameLength);

        if (!name.All(c => char.IsLetterOrDigit(c) || c is ' ' or '-'))
            throw new DomainException(UserErrors.UserLastNameInvalidCharacters);

        return name;
    }
}
