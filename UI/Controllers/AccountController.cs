using BusinessLogic.Contracts;
using BusinessLogic.Dtos;
using Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUser _user;
        public AccountController(IUser user)
        {
            _user = user;
        }
        public async Task<IActionResult> LoginAsync(UsersDto users)
        {
            users.Email = "admin@gmail.com";
            users.Password = "Admin@123";
            users.ConfirmPassword = "Admin@123";
         //   var us = _user.GetUserByEmailAsync(users.Email);

            var x  =await _user.LoginAsync(users);

          //  var sn = new SignInManager < TbBaseUsers >


            return RedirectToAction("Logout");
        }
        public async Task<ActionResult> Logout()
        {
            var id = _user.GetCurrenUser();
            return Redirect("/country/add");
        }
    }
}
