using MLHub.Api.Features.PilotHours;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddPilotHoursPrediction(builder.Environment.ContentRootPath, builder.Configuration["Models:Folder"]);
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Lets the Angular dev server (http://localhost:4200) call this API from the browser.
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseCors();
app.MapControllers();

// API reference page at /scalar/v1, for development only.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
app.Run();
