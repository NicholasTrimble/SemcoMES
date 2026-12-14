using Microsoft.AspNetCore.Identity;

namespace SemcoMes.Security
{
    public class FlaktgroupEmailValidator : IUserValidator<IdentityUser>
    {
        private const string AllowedDomain = "@flaktgroup.com";

        public Task<IdentityResult> ValidateAsync(UserManager<IdentityUser> manager, IdentityUser user)
        {
            if (string.IsNullOrWhiteSpace(user.Email) ||
                !user.Email.Trim().EndsWith(AllowedDomain, StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult(IdentityResult.Failed(new IdentityError
                {
                    Code = "InvalidEmailDomain",
                    Description = $"Access restricted. You must register with a valid {AllowedDomain} email address."
                }));
            }

            return Task.FromResult(IdentityResult.Success);
        }
    }
}