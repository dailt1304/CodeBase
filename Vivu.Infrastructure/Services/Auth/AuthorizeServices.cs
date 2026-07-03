using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Vivu.Application.Interfaces.Auth;
using Vivu.Domain.Entities;

namespace Vivu.Infrastructure.Services.Auth
{
    public class AuthorizeServices : IAuthorizeServices
    {
        public Task InitiatePasswordReset(string email)
        {
            throw new NotImplementedException();
        }

        public Task<User> LoginWithGoogle(ClaimsPrincipal claimsPrincipal)
        {
            throw new NotImplementedException();
        }

        public Task Logout(User user)
        {
            throw new NotImplementedException();
        }

        public Task ResendEmailConfirmationAsync(User user)
        {
            throw new NotImplementedException();
        }

        public Task<bool> VerifyPasswordResetToken(string token)
        {
            throw new NotImplementedException();
        }
    }
}
