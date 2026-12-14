

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs.search;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[Route("api/[controller]")]
[ApiController]

public class SearchController : Controller
{
    private readonly SearchService _searchService;

    public SearchController(SearchService searchService)
    {
        _searchService = searchService;
    }

    [HttpPost("Search")]
    [Authorize]
    public async Task<IActionResult> SearchProject([FromBody] SearchProjectRequestDto request)
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var response = await _searchService.SearchProjectAsync(userId, request.Keyword);
        return StatusCode(response.StatusCode, response);
    }

}
