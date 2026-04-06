using Dapper;
using Domain.Modelse;
using Infrastructure.Data;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class ClubService(ApplicationDbContext context) : IClubService
{
    private readonly ApplicationDbContext _context = context;
    public async Task AddClubAsync(Club club)
    {
        using var connection = _context.Connection();
        var query = "insert into clubs(name, city, foundyear) values(@Name, @City, @FoundYear)";
        await connection.ExecuteAsync(query, club);
    }

    public async Task DeleteClubAsync(int id)
    {
        using var connection = _context.Connection();
        var query = "delete from clubs where id=@id";
        await connection.ExecuteAsync(query, new{id});
    }

    public async Task<Club> GetClubAsync(int id)
    {
        using var connection = _context.Connection();
        var query = "select * from clubs where id=@id";
        return await connection.QueryFirstOrDefaultAsync<Club>(query, new {id})??new();
    }

    public async Task<List<Club>> GetAllClubAsync()
    {
        using var connection = _context.Connection();
        var query = "select * from clubs";
        var players = await connection.QueryAsync<Club>(query);
        return players.ToList();
    }

    public async Task UpdateClubAsync(Club club)
    {
        using var connection = _context.Connection();
        var query = "update clubs set name=@Name, city=@City, foundedyear=@FoundedYear where id=@id";
        await connection.ExecuteAsync(query, club);
    }

}
