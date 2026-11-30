using Microsoft.EntityFrameworkCore;
using SurveyClub.Models;
using SurveyClub.Repos;
using SurveyClub.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString(
        "DefaultConnection"

        )));

// تسجيل الـ Generic Repository (Open Generic)
builder.Services.AddScoped(typeof(IGlobalRepo<>), typeof(GlobalRepo<>));
//builder.Services.AddScoped(typeof(IGlobalService<>), typeof(GlobalService<>));
builder.Services.AddScoped<IPollsService,PollsService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "SurveyClub API v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
