using Microsoft.AspNetCore.Authentication.Cookies;
using NotesApp.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Configure Services
builder.Services.AddControllers();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/index.html";
        options.LogoutPath = "/api/account/logout";
        options.AccessDeniedPath = "/index.html";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
        options.Events = new CookieAuthenticationEvents
        {
            OnRedirectToLogin = context =>
            {
                context.Response.StatusCode = 401;
                return Task.CompletedTask;
            }
        };
    });

// 2. Build the Application
var app = builder.Build();

// 3. Configure the HTTP request pipeline (Middleware)
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();

// This middleware must be placed before UseStaticFiles() to serve index.html by default.
app.UseDefaultFiles();

// This middleware serves static files from the wwwroot folder.
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// 4. Run the Application
app.Run();