using GETTER.Domain.Common.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace GETTER.Application.Users.GetUsers;


public sealed record UserDto
{
    public Guid Id { get; init; }
    public string FirstName { get; init; }
    public string LastName { get; init; }
    public string Email { get; init; }
    public string Phone { get; init; }

    public UserDto(Guid id, string firstName, string lastName, string email, string phone)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
    }
}