using DuedentIdentityServer.Data;
using DuedentIdentityServer.Models;
using Duende.IdentityModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Security.Claims;

namespace DuedentIdentityServer
{
    public class SeedData
    {
        public static void EnsureSeedData(WebApplication app)
        {
            using (var scope = app.Services.GetRequiredService<IServiceScopeFactory>().CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                context.Database.Migrate();

                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

                // Create "reader" role
                if (!roleManager.RoleExistsAsync("reader").Result)
                {
                    var result = roleManager.CreateAsync(new IdentityRole("reader")).Result;
                    if (!result.Succeeded)
                    {
                        throw new Exception(result.Errors.First().Description);
                    }
                }

                // Create "admin" role
                if (!roleManager.RoleExistsAsync("admin").Result)
                {
                    var result = roleManager.CreateAsync(new IdentityRole("admin")).Result;
                    if (!result.Succeeded)
                    {
                        throw new Exception(result.Errors.First().Description);
                    }
                }


                var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var alice = userMgr.FindByNameAsync("alice").Result;
                if (alice == null)
                {
                    alice = new ApplicationUser
                    {
                        UserName = "alice",
                        Email = "AliceSmith@example.com",
                        EmailConfirmed = true,

                    };
                    var result = userMgr.CreateAsync(alice, "Pass123$").Result;
                    if (!result.Succeeded)
                    {
                        throw new Exception(result.Errors.First().Description);
                    }

                    var aliceUser = userMgr.FindByNameAsync("alice").Result;
                    var aliceRole = userMgr.IsInRoleAsync(aliceUser, "reader").Result;
                    if (!aliceRole)
                    {
                        // This adds entry to AspNetUserRoles table
                        var result1 = userMgr.AddToRoleAsync(aliceUser, "reader").Result;
                    }

                    result = userMgr.AddClaimsAsync(alice, new Claim[]{
                                new Claim(JwtClaimTypes.Name, "Alice Smith"),
                                new Claim(JwtClaimTypes.GivenName, "Alice"),
                                new Claim(JwtClaimTypes.FamilyName, "Smith"),
                                new Claim(JwtClaimTypes.Role, "reader"),
                                new Claim(JwtClaimTypes.WebSite, "http://alice.example.com"),
                            }).Result;
                    if (!result.Succeeded)
                    {
                        throw new Exception(result.Errors.First().Description);
                    }
                    Log.Debug("alice created");
                }
                else
                {

                    Log.Debug("alice already exists");
                }

                var bob = userMgr.FindByNameAsync("bob").Result;
                if (bob == null)
                {
                    bob = new ApplicationUser
                    {
                        UserName = "bob",
                        Email = "BobSmith@example.com",
                        EmailConfirmed = true
                    };
                    var result = userMgr.CreateAsync(bob, "Pass123$").Result;
                    if (!result.Succeeded)
                    {
                        throw new Exception(result.Errors.First().Description);
                    }

                    var bobUser = userMgr.FindByNameAsync("bob").Result;
                    var bobRole = userMgr.IsInRoleAsync(bobUser, "admin").Result;
                    if (!bobRole)
                    {
                        // This adds entry to AspNetUserRoles table
                        var result1 = userMgr.AddToRoleAsync(bobUser, "admin").Result;
                    }

                    result = userMgr.AddClaimsAsync(bob, new Claim[]{
                                new Claim(JwtClaimTypes.Name, "Bob Smith"),
                                new Claim(JwtClaimTypes.GivenName, "Bob"),
                                new Claim(JwtClaimTypes.FamilyName, "Smith"),
                                new Claim(JwtClaimTypes.Role, "admin"),
                                new Claim(JwtClaimTypes.WebSite, "http://bob.example.com"),
                            }).Result;
                    if (!result.Succeeded)
                    {
                        throw new Exception(result.Errors.First().Description);
                    }
                    Log.Debug("bob created");
                }
                else
                {
                    Log.Debug("bob already exists");
                }
            }
        }
    }
}
