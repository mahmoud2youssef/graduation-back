using ADHD_PRO.Api.Models;

namespace ADHD_PRO.Api.Services
{
    public interface ITokenService { string GenerateToken(User user); }
}
