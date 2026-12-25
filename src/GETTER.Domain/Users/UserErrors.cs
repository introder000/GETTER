using GETTER.Domain.Common;

namespace GETTER.Domain.Users;

public static class UserErrors
{
    public static readonly Error UserFirstNameLength =
       new("User.FirstName.Length", "User fisrtname must be between 3 and 50 characters long.");
    public static readonly Error UserLastNameLength =
       new("User.LastName.Length", "User lastname must be between 3 and 50 characters long.");
    public static readonly Error UserFirstNameInvalidCharacters =
        new("User.FirstName.InvalidCharacters", "User firstname can only contain letters");
    public static readonly Error UserLastNameInvalidCharacters =
        new("User.LastName.InvalidCharacters", "User lastname can only contain letters");

    public static readonly Error UserEmailAlreadyExists =
       new("User.Email.AlreadyExists", "User is already Exists.");

    public static readonly Error UserNotFound =
    new("User.NotFound", "User was not found.");
}
