using MyWebApi.Entities;

namespace MyWebApi.DTOs;

public class LoginModel
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
public class RegisterModel
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string IdCard { get; set; } = string.Empty;
}

public class AccountCreationResult
{
    public UserAccount UserAccount { get; set; }
    public CreateCustomerDto? Customer { get; set; }
}