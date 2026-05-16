using Monitorim.Api.Entities;
using Monitorim.Api.Models;

namespace Monitorim.Api.Services;

public interface ITokenService
{
    LoginResponse Generate(User user, string roleName);
}
