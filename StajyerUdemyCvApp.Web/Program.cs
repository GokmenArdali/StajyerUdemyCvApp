using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.FileSystemGlobbing.Internal.Patterns;
using StajyerUdemyCvApp.Business.IOC.Microsoft;
using System.Configuration;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Data.SqlClient;
using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Connections;
using FluentValidation;
using StayjerUdemyCvApp.DataAccess.Interfaces;
using StayjerUdemyCvApp.DataAccess.Concrete.Dapper;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;
var connectionString = configuration.GetConnectionString("connectionMssql");


// Add services to the container
//ConfigurationManager configuration = builder.Configuration;
IWebHostEnvironment environment = builder.Environment;
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();
builder.Services.AddFluentValidationAutoValidation().AddFluentValidationClientsideAdapters();
builder.Services.AddAutoMapper(typeof(Program));

builder.Services.AddScoped(con => new SqlConnection(connectionString));


builder.Services.AddHttpContextAccessor();


builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
{
    options.Cookie.HttpOnly= true; //Cookielerin document.cookie ile console'da görünmesini engellemek için
    options.Cookie.Name = "UdemyCookie"; //Tarayýcýda görünecek isim 
    options.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Strict; //Strict cookielerin diðer web sayfalarýnda kullanýmýný engeller, Lax kullanýma açar.
    options.Cookie.SecurePolicy = Microsoft.AspNetCore.Http.CookieSecurePolicy.SameAsRequest;   //http ve https ile çalýþmasýna olanak saðlar 
    options.ExpireTimeSpan=TimeSpan.FromDays(14); //Cookielerin kaç gün tutulacaðýný belirler
    options.LoginPath = new Microsoft.AspNetCore.Http.PathString("/Auth/Login");
});

builder.Services.AddCustomDependencies(builder.Configuration);
//builder.Services.AddCustomDependencies(configuration);
//builder.Services.AddControllersWithViews().AddFluentValidation();
builder.Services.AddFluentValidationAutoValidation().AddControllersWithViews();

builder.Services.AddTransient<IAppUserRepository, DpAppUserRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}


app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseDefaultFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
    

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(name: "areas", pattern: "{area=Admin}/{controller=Home}/{action=Index}/{id?}");

    endpoints.MapControllerRoute(name: "deafult", pattern: "{controller=Home}/{action=Index}/{id?}");
});

app.MapRazorPages();
app.MapDefaultControllerRoute();

app.Run();
