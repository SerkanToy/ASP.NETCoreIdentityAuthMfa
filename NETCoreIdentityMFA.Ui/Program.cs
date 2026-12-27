using Microsoft.AspNetCore.Authorization;
using NETCoreIdentityMFA.Ui.Models.PolicyAuthorization;
using NETCoreIdentityMFA.Ui.Models.PolicyAuthorization.Handler;
using System.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddAuthentication(options => 
    options.DefaultScheme = "CookieAuth"
).AddCookie("CookieAuth", opt =>
    {
        opt.Cookie.Name = "CookieAuth";
        opt.LoginPath = "/Login";
        opt.LogoutPath = "/Logout";
        opt.AccessDeniedPath = "/accessdenied";
        opt.ExpireTimeSpan = TimeSpan.FromSeconds(200);
    });

/*builder.Services.AddAuthentication("AdminCookieAuth")
    .AddCookie("AdminCookieAuth", opt =>
    {
        opt.Cookie.Name = "AdminCookieAuth";
        opt.LoginPath = "/Login";
        opt.LogoutPath = "/Logout";
        opt.AccessDeniedPath = "/accessdenied";
    });*/

builder.Services.AddAuthorization(opt =>
{
    opt.AddPolicy(name: "ArchiveDepartman", policy => policy.RequireClaim("Departman", "Archive").RequireClaim("Admin"));
    opt.AddPolicy(name: "ManagerOnly", policy => policy.RequireAssertion(addPolicy =>
        addPolicy.User.HasClaim(v => v.Type == "Admin" || v.Type == "Manager")
    ));
    opt.AddPolicy(name: "AdminOnly", policy => policy.RequireClaim("Admin"));
    opt.AddPolicy(name: "HRManager", policy => policy.Requirements.Add(new HRManagerProbationRequirement(3)));
});

builder.Services.AddHttpClient("Api", client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetSection("ApiUrl").Value!);
    client.DefaultRequestHeaders.Accept.Add(
        new MediaTypeWithQualityHeaderValue("application/json"));
});

builder.Services.AddSingleton<IAuthorizationHandler, DepartmanAuthorizationHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, HRManagerProbationHandler>();

builder.Services.AddSession(session =>
{
    session.Cookie.HttpOnly = true;
    session.IdleTimeout = TimeSpan.FromMinutes(20);
    session.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();


app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
