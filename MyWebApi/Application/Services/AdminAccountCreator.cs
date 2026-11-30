using MyWebApi.DTOs;
using MyWebApi.Entities;
using MyWebApi.Interfaces;

namespace MyWebApi.Services;

public class AdminAccountCreator : AccountCreator
{
    private readonly IPasswordHasher _passwordHasher;

    public AdminAccountCreator(IPasswordHasher passwordHasher)
    {
        _passwordHasher = passwordHasher;
    }
    public override AccountCreationResult Create(RegisterModel user)
    {
        AccountCreationResult result = new AccountCreationResult();
        
        UserAccount newUser = new();
        newUser.Username = user.Username;
        newUser.PasswordHash = _passwordHasher.HashPassword(user.Password);
        newUser.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
        newUser.Email = user.Email;
        newUser.Role = Roles.Admin;
        
        result.Customer = null;
        result.UserAccount =  newUser;
        return result;
    }
}