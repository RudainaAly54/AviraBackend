using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using PoultryMonitoringSystem.Core.Constants;

namespace PoultryMonitoringSystem.Infrastructure.Identity;

public class AdminSeeder(UserManager<ApplicationUser> userManager, IConfiguration configuration)
{
    public async Task SeedAsync()
    {
        if ((await userManager.GetUsersInRoleAsync(RoleNames.Admin)).Count > 0)
        {
            Console.WriteLine("An Admin already exists. Nothing to do.");
            return;
        }

        var email = GetRequired("InitialAdmin:Email");
        var password = GetRequired("InitialAdmin:Password");
        var fullName = GetRequired("InitialAdmin:FullName");

        // Never promote an existing account automatically
        if (await userManager.FindByEmailAsync(email) is not null)
            throw new InvalidOperationException("A user with this email already exists.");

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = fullName,
            EmailConfirmed = true
        };

        EnsureSucceeded(await userManager.CreateAsync(user, password));

        var roleResult = await userManager.AddToRoleAsync(user, RoleNames.Admin);
        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);
            EnsureSucceeded(roleResult);
        }

        Console.WriteLine("Initial Admin created.");
    }

    private string GetRequired(string key) =>
        !string.IsNullOrWhiteSpace(configuration[key])
            ? configuration[key]!
            : throw new InvalidOperationException($"Missing configuration value '{key}'.");

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(
                string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}