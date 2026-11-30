using MyWebApi.DTOs;
using MyWebApi.Entities;
using MyWebApi.Interfaces;

namespace MyWebApi.Services;

public class CustomerAccountCreator : AccountCreator
{
    private readonly IPasswordHasher _passwordHasher;

    public CustomerAccountCreator(IPasswordHasher passwordHasher)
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
            newUser.Role = Roles.Customer;
            
            CreateCustomerDto newCustomer = new();
            newCustomer.FirstName = user.FirstName;
            newCustomer.LastName = user.LastName;
            newCustomer.UserId = newUser.Id;
            newCustomer.CardBalance = 10000;
            newCustomer.IdCard = user.IdCard;
            result.Customer = newCustomer;
            result.UserAccount =  newUser;
        return result;
    }
}