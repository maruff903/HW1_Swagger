using Domain.Modelse;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ClubControllers(IClubService clubService) : ControllerBase
{
    private readonly IClubService service = clubService;

    [HttpGet]
    public async Task<List<Club>> GetAllClubAsync()
    {
        return await service.GetAllClubAsync();
    }

    [HttpPost]
    public async Task AddClubAsync(Club club)
    {
        await service.AddClubAsync(club);
    }

    [HttpDelete]
    public async Task DeleteClubAsync(int id)
    {
        await service.DeleteClubAsync(id);
    }

    [HttpGet("{id:int}")]
    public async Task<Club> GetClubAsync(int id)
    {
        return await service.GetClubAsync(id);
    }

    [HttpPut]
    public async Task UpdateClubAsync(Club club)
    {
        await service.UpdateClubAsync(club);
    }
}
