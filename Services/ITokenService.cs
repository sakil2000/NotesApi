
using NotesApi.Models;

namespace NotesApi.Services
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
