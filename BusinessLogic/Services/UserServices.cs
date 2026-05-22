using BusinessLogic.Contracts;
using BusinessLogic.Dtos;
using Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace BusinessLogic.Services;

public class UserServices : IUser
{
    private readonly UserManager<TbBaseUsers> _userManager;
    private readonly SignInManager<TbBaseUsers> _signInManager;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserServices(UserManager<TbBaseUsers> userManager, SignInManager<TbBaseUsers> signInManager , IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public async Task<IEnumerable<UsersDto>> GetAllUsersAsync()
    {
        var user = await _userManager.Users.ToListAsync();
        return user.Select(x => new UsersDto
        {
            Id = x.Id,
            Email = x.Email
        });
    }
    public async Task<UsersDto> GetUserByIdAsync(Guid Id)
    {
        var user = await _userManager.FindByIdAsync(Id.ToString());
        if(user == null)
        {
            return null;
        }
        return new UsersDto { Id = user.Id , Email =  user.Email };
    }
    public async Task<UsersDto> GetUserByEmailAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return null;
        }
        return new UsersDto { Id = user.Id, Email = user.Email };
    }
    public async Task<UserResultDto> LoginAsync(UsersDto userDto)
    {
        var user = await _userManager.FindByEmailAsync(userDto.Email);
        if (user == null)
        {
            return new UserResultDto
            {
                Success = false,
                Errors = new[] { "Invalid email or password." }
            };
        }
        var result = await _signInManager.PasswordSignInAsync(user, userDto.Password,true, lockoutOnFailure: false);
        if (result.Succeeded)
        {
            // Generate token (you'll need to implement JWT token generation)
            var token =" GenerateJwtToken(user)";

            return new UserResultDto
            {
                Success = true,
                Token = token
            };
        }
        return new UserResultDto
        {
            Success = false,
            Errors = new[] { "Invalid login attempt." }
        };
    }

    public async Task LogOut()
    {
        await _signInManager.SignOutAsync();
    }

    public async Task<UserResultDto> RegisterAsync(UsersDto userDto)
    {
        if (userDto.Password != userDto.ConfirmPassword)
        {
            return new UserResultDto
            {
                Success = false,
                Errors = new[] { "Password and confirmation password do not match." }
            };
        }
        var user = new TbBaseUsers
        {
            UserName = userDto.Email,
            Email = userDto.Email,
            // Set other properties as needed
        };

        var result = await _userManager.CreateAsync(user, userDto.Password);

        if (result.Succeeded)
        {
            await _signInManager.SignInAsync(user, isPersistent: false);

            // Generate token for new user
            var token = "GenerateJwtToken(user)";

            return new UserResultDto
            {
                Success = true,
                Token = token
            };
        }

        return new UserResultDto
        {
            Success = false,
            Errors = result.Errors.Select(e => e.Description)
        };
    }

    async Task<Guid> IUser.GetCurrenUser()
    {
        var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.Parse(userId);
    }
}


