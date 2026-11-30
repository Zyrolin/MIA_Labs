using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MyWebApi.Entities;
using MyWebApi.Services;
using MyWebApi.Interfaces;
using MyWebApi.DTOs;

namespace MyWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = nameof(Roles.Admin))]
public class AdminAccountsController : ControllerBase
{
    private readonly IUserAccountService _userAccountService;
    private readonly AdminAccountCreator _adminAccountCreator;

    public AdminAccountsController(
        IUserAccountService userAccountService,
        AdminAccountCreator adminAccountCreator)
    {
        _userAccountService = userAccountService;
        _adminAccountCreator = adminAccountCreator;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterModel user)
    {
        var existingUserAccount = await _userAccountService.GetByEmailAsync(user.Email);
        if (existingUserAccount != null)
            return BadRequest("Користувач уже існує.");

        var creationResult = _adminAccountCreator.Create(user);

        await _userAccountService.CreateAsync(creationResult.UserAccount);

        return Ok("Адміністратор зареєстрований.");
    }
}
