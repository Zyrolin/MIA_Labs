using MyWebApi.Entities;
using MyWebApi.DTOs;
namespace MyWebApi.Services;

public abstract class AccountCreator
{
    public abstract AccountCreationResult Create(RegisterModel model);
}