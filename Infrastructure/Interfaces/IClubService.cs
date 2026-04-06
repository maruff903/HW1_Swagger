using Domain.Modelse;

namespace Infrastructure.Interfaces;

public interface IClubService
{
    Task AddClubAsync(Club club);
    Task<List<Club>> GetAllClubAsync();
    Task<Club> GetClubAsync(int id);
    Task DeleteClubAsync(int id);
    Task UpdateClubAsync(Club club);
}
