using WebApplication1.DTOs.ApiResponse;
using WebApplication1.DTOs.search;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class SearchService
    {
        private readonly SearchRepository _searchRepository;

        public SearchService(
           SearchRepository searchRepository)
        {
            _searchRepository = searchRepository;
        }

        public async Task<ApiResponse<List<SearchTaskResponseDto>>> SearchProjectAsync(int userId, string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return new ApiResponse<List<SearchTaskResponseDto>>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Status = false,
                    Message = "Vui lòng nhập từ khóa",
                    Data = new List<SearchTaskResponseDto>()
                };
            }

            //tìm kiếm Project
            var project = await _searchRepository.SearchProjectAsync(keyword.Trim(), userId);


            var result = project.Select(p => new SearchTaskResponseDto
            {
                Id = p.Id,
                NameProject = p.nameProject,
                Status = p.status,
                UserId = p.UserId,
                CreatedByEmail = p.User?.Email
            }).ToList();

            return new ApiResponse<List<SearchTaskResponseDto>>
            {
                StatusCode = StatusCodes.Status200OK,
                Status = true,
                Message = "Tìm kiếm thành công",
                Data = result,
                Errors = new List<string>()
            };
        }
    }
}
