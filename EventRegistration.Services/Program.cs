using EventRegistration.Services.Data;
using Microsoft.EntityFrameworkCore;
using EventRegistration.Services.Business;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<EventRegistrationContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddScoped<EventTypeData>();
builder.Services.AddScoped<EventTypeBusiness>();
builder.Services.AddScoped<AppConfigurationData>();
builder.Services.AddScoped<AppConfigurationBusiness>();
builder.Services.AddScoped<VenueData>();
builder.Services.AddScoped<VenueBusiness>();
builder.Services.AddScoped<AttendeeData>();
builder.Services.AddScoped<AttendeeBusiness>();
builder.Services.AddScoped<EventData>();
builder.Services.AddScoped<EventBusiness>();
builder.Services.AddScoped<RegistrationData>();
builder.Services.AddScoped<RegistrationBusiness>();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
