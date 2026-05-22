using DataAccess.Contracts;
using DataAccess.Repositories;
using DataAccess.DBContext;
using Microsoft.EntityFrameworkCore;
using Serilog;
using BusinessLogic.Services;
using BusinessLogic.Contracts;
using BusinessLogic.Mapping;
using UI;
using Domain.Models;
using Microsoft.AspNetCore.Identity;
using UI.Services;

var builder = WebApplication.CreateBuilder(args);

RegisterServices.RegisterServicesUi(builder);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthentication();

app.UseRouting();

app.UseAuthorization();

app.UseEndpoints(static endpoints =>
{
    _ = endpoints.MapControllerRoute(
         name: "default",
         pattern: "{controller=Home}/{action=Index}/{id?}"
     );
    _ = endpoints.MapControllerRoute(
   name: "Admin",
   pattern: "{Area=exists}/{Controller=Home}/{Action=Index}/{Id?}"
   );
});
using (var scope = app.Services.CreateScope()) {
    var services = scope.ServiceProvider;
    var userManager = services.GetRequiredService<UserManager<TbBaseUsers>>();
    var rolManager = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
    var dbContext = services.GetRequiredService<ShippingProjectContext>();
    //await dbContext.Database.MigrateAsync();
    await ContextConfig.SeedDataAsync(dbContext, userManager, rolManager);
}


app.Run();