using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using StudentEventManagement.Data;
using StudentEventManagement.Middleware;
using StudentEventManagement.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Database ─────────────────────────────────────────────────────────────────
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Business Logic Services (Dependency Injection) ───────────────────────────
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IRegistrationService, RegistrationService>();
builder.Services.AddScoped<IFeedbackService, FeedbackService>();

// ── Controllers ───────────────────────────────────────────────────────────────
builder.Services.AddControllers();

// ── OpenAPI (.NET 10 built-in) ────────────────────────────────────────────────
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, ct) =>
    {
        document.Info.Title       = "Student Event Management API";
        document.Info.Version     = "v1";
        document.Info.Description = "RESTful API for managing student events, registrations, and feedback.";
        return Task.CompletedTask;
    });
});

var app = builder.Build();

// ── Global Exception Handling (must be registered first) ─────────────────────
app.UseGlobalExceptionHandler();

// ── OpenAPI + Scalar UI (available in all environments for development ease) ──
app.MapOpenApi();               // /openapi/v1.json
app.MapScalarApiReference();    // /scalar/v1

// ── Remove HTTPS redirect (using HTTP only during development) ────────────────
// app.UseHttpsRedirection();   // disabled — no HTTPS cert configured

app.UseAuthorization();
app.MapControllers();

app.Run();
