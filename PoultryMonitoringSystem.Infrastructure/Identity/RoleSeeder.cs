using Microsoft.AspNetCore.Identity;
using PoultryMonitoringSystem.Core.Constants;

namespace PoultryMonitoringSystem.Infrastructure.Identity;

public class RoleSeeder(RoleManager<IdentityRole> roleManager)
{
    public async Task SeedAsync()
    {
        foreach (var roleName in RoleNames.All)
        {
            if (await roleManager.RoleExistsAsync(roleName))
                continue;

            var result = await roleManager.CreateAsync(new IdentityRole(roleName));

            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to create role '{roleName}': {errors}");
            }
        }
    }
}