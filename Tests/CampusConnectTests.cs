using System.ComponentModel.DataAnnotations;
using CampusConnect.Models;
using CampusConnect.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CampusConnect.Tests;

public sealed class CampusConnectTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public CampusConnectTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, config) =>
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] =
                        @"Data Source=C:\Users\Nurdaulet\Desktop\тапсырмааа6\campusconnect.db"
                }));
        });
    }

    [Fact]
    public void T01_Register_view_model_accepts_valid_information()
    {
        var model = new RegisterViewModel
        {
            FirstName = "Aidos",
            LastName = "Karabaev",
            Email = "aidos@example.test",
            Password = "Valid123",
            ConfirmPassword = "Valid123"
        };
        Assert.Empty(Validate(model));
    }

    [Fact]
    public void T11_Required_fields_report_validation_errors()
    {
        var model = new RegisterViewModel();
        var errors = Validate(model);
        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(RegisterViewModel.FirstName)));
        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(RegisterViewModel.Email)));
    }

    [Fact]
    public async Task T03_Student_area_redirects_anonymous_user_to_login()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        var response = await client.GetAsync("/Students");
        Assert.Equal(System.Net.HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/Login", response.Headers.Location?.ToString());
    }

    [Fact]
    public async Task T09_Production_error_does_not_expose_stack_trace()
    {
        var factory = _factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Production");
            builder.ConfigureAppConfiguration((_, config) =>
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] =
                        @"Data Source=C:\Users\Nurdaulet\Desktop\тапсырмааа6\campusconnect.db"
                }));
        });
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/Home/DefinitelyMissing");
        var content = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("at System.", content);
        Assert.DoesNotContain("StackTrace", content);
        Assert.DoesNotContain("Data Source=", content);
    }

    [Fact]
    public async Task T04_T05_Search_and_pagination_preserve_matching_students()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<CampusConnect.Data.AppDbContext>()
            .UseSqlite(connection)
            .Options;
        await using var context = new CampusConnect.Data.AppDbContext(options);
        await context.Database.EnsureCreatedAsync();
        for (var i = 1; i <= 7; i++)
        {
            context.Students.Add(new Student
            {
                FirstName = $"Student{i}",
                LastName = "Test",
                Specialty = i % 2 == 0 ? "Computer Science" : "Mathematics",
                Email = $"student{i}@example.test"
            });
        }
        await context.SaveChangesAsync();

        var matching = await context.Students
            .Where(student => student.Specialty.Contains("Computer"))
            .OrderBy(student => student.Id)
            .Skip(0)
            .Take(5)
            .ToListAsync();
        Assert.Equal(3, await context.Students.CountAsync(student => student.Specialty.Contains("Computer")));
        Assert.All(matching, student => Assert.Contains("Computer", student.Specialty));
    }

    [Fact]
    public async Task T12_Identity_tables_and_roles_can_be_created()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<CampusConnect.Data.AppDbContext>()
            .UseSqlite(connection)
            .Options;
        await using var context = new CampusConnect.Data.AppDbContext(options);
        await context.Database.EnsureCreatedAsync();
        context.Roles.Add(new Microsoft.AspNetCore.Identity.IdentityRole("Admin"));
        context.Roles.Add(new Microsoft.AspNetCore.Identity.IdentityRole("Student"));
        await context.SaveChangesAsync();
        Assert.Equal(2, await context.Roles.CountAsync());
    }

    private static List<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }
}
