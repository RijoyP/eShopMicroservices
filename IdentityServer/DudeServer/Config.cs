using Duende.IdentityServer;
using Duende.IdentityServer.Models;

namespace DudeServer
{
    public static class Config
    {
        public static IEnumerable<IdentityResource> IdentityResources =>
            new IdentityResource[]
            {
                new IdentityResources.OpenId(),
                new IdentityResources.Profile(),
                new IdentityResource("roles", "User roles", new[] { "role" })
            };

        public static IEnumerable<ApiScope> ApiScopes =>
            new ApiScope[]
            {
                new ApiScope("orderApi.read", "Read Access to Order API"),
                new ApiScope("orderApi.write", "Write Access to Order API")
            };

        public static IEnumerable<ApiResource> ApiResources =>
             new ApiResource[]
            {
                new ApiResource("orderApi", "Order API")
                {
                    Scopes = { "orderApi.read", "orderApi.write" },
                    UserClaims = { "roles" }
                }
            };

        public static IEnumerable<Client> Clients(IConfiguration config)
        {
            var clientUrl = config["ClientUrls:RazorClient"]!;

            return new Client[]
            {
                new Client
                {
                    ClientId = "razorclient",
                    ClientSecrets = { new Secret("49C1A7E1-0C79-4A89-A3D6-A37998FB86B0".Sha256()) },

                    AllowedGrantTypes = GrantTypes.Code,
                    RequireConsent = true,

                    RedirectUris = { $"{clientUrl}/signin-oidc" },
                    FrontChannelLogoutUri = $"{clientUrl}/signout-oidc",
                    PostLogoutRedirectUris = { $"{clientUrl}/signout-callback-oidc" },
                    AllowedCorsOrigins = { clientUrl },

                    AllowedScopes = { "openid", "profile", "roles", "orderApi.read", "orderApi.write" }
                }
            };
        }
    }
}
