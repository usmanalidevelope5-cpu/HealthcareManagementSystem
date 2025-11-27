
using Healthcare.Application.Mappings;
using Healthcare.Domain.Entities;
using Healthcare.Domain.Repositories;
using Healthcare.Infrastructure.Data;
using Healthcare.Infrastructure.Repositories;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HealthcareAPI;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllers();
        builder.Services.AddAuthorization();

        // Add Entity Framework
        builder.Services.AddDbContext<HealthcareDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

        // Add MediatR
        builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(MappingProfile).Assembly));

        // Add repositories
        builder.Services.AddScoped<IPatientRepository, PatientRepository>();
        builder.Services.AddScoped<IUserRepository, UserRepository>();
        
        // Add services
        builder.Services.AddScoped<Healthcare.Application.Services.IUserService, Healthcare.Application.Services.UserService>();
        builder.Services.AddScoped<IPasswordHasher<Healthcare.Domain.Entities.User>, PasswordHasher<Healthcare.Domain.Entities.User>>();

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
    }
}
