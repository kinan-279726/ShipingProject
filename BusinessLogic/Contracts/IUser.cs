using BusinessLogic.Dtos;
using Domain.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogic.Contracts;
public interface IUser
{
    public Task<UserResultDto> RegisterAsync(UsersDto userDto);

    public Task<UserResultDto> LoginAsync(UsersDto userDto);

    public Task LogOut();

    public Task<UsersDto> GetUserByIdAsync(Guid Id);

    public  Task<UsersDto> GetUserByEmailAsync(string email);

    public Task<IEnumerable<UsersDto>> GetAllUsersAsync();

    public Task<Guid> GetCurrenUser();
}

