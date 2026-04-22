namespace UserService.Application.DTOs;

//using Record coz
//Immutable by default
//represents data not behavior
//Value Based equality -> two dtos with same data are considered equal 
//less boilerplate
//safer in multilayer system
public record RegisterUserDto
    (
        string FirstName,
        string LastName,
        string Email,
        string Password
    );