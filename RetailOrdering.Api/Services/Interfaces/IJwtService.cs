using RetailOrdering.Api.Models;

namespace RetailOrdering.Api.Services.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}