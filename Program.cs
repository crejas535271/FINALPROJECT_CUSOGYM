using CUSO_FinalProject.Data;
using CUSO_FinalProject.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Connection string
var conn = builder.Configuration.GetConnectionString("DefaultConnection");

// 🔹 Add EF Core DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(conn));

// 🔹 Add MVC
builder.Services.AddControllersWithViews();

// 🔹 Add session support
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.None;
});

// 🔹 Persist data protection keys (required for consistent auth/antiforgery in IIS)
var keysPath = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "keys");
Directory.CreateDirectory(keysPath);
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(keysPath))
    .SetApplicationName("CUSO_FinalProject");

var app = builder.Build();

// 🔹 Middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

// Only redirect to HTTPS if explicitly enabled via configuration (helps on HTTP-only IIS)
if (string.Equals(app.Configuration["EnableHttpsRedirect"], "true", StringComparison.OrdinalIgnoreCase))
{
    app.UseHttpsRedirection();
}
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // ✅ Must be before UseAuthorization
app.UseAuthentication();
app.UseAuthorization();

// 🔹 Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 🔹 Ensure required tables exist (Leads, Campaigns) in existing databases
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    try
    {
        db.Database.ExecuteSqlRaw(@"
IF OBJECT_ID(N'[dbo].[Leads]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Leads](
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Name] NVARCHAR(120) NOT NULL,
        [Email] NVARCHAR(256) NULL,
        [Phone] NVARCHAR(50) NULL,
        [Stage] NVARCHAR(80) NOT NULL DEFAULT('Prospect'),
        [Program] NVARCHAR(200) NULL,
        [Amount] DECIMAL(18,2) NULL,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT(SYSDATETIME()),
        [UpdatedAt] DATETIME2 NULL,
        [Notes] NVARCHAR(500) NULL
    );
END

IF OBJECT_ID(N'[dbo].[Admins]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Admins](
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Email] NVARCHAR(256) NOT NULL,
        [PasswordHash] NVARCHAR(500) NOT NULL,
        [FullName] NVARCHAR(160) NOT NULL
    );
END

IF OBJECT_ID(N'[dbo].[Campaigns]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Campaigns](
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Name] NVARCHAR(120) NOT NULL,
        [Channel] NVARCHAR(40) NOT NULL,
        [AudienceSegment] NVARCHAR(120) NULL,
        [ScheduleAt] DATETIME2 NULL,
        [Status] NVARCHAR(40) NOT NULL DEFAULT('Draft'),
        [OpenRate] FLOAT NULL,
        [ClickRate] FLOAT NULL,
        [Conversions] INT NULL,
        [Notes] NVARCHAR(500) NULL,
        [CreatedAt] DATETIME2 NOT NULL DEFAULT(SYSDATETIME()),
        [UpdatedAt] DATETIME2 NULL
    );
END");
    }
    catch { }
}

app.Run();
