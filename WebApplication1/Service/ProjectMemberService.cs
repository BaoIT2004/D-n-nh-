using WebApplication1.DTOs.ApiResponse;
using WebApplication1.DTOs.Member;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class ProjectMemberService
    {
        private readonly ProjectRepository _projectRepository;
        private readonly ProjectMemberRepository _projectMemberRepository;
        public ProjectMemberService(
            ProjectRepository projectRepository,
            ProjectMemberRepository projectMemberRepository)
        {
            _projectRepository = projectRepository;
            _projectMemberRepository = projectMemberRepository;
        }


        public async Task<ApiResponse<ProjectMembersResponseDto>> AddMemberAsync(int projectId, int userId, ProjectMembersRequestDto request)
        {
            var project = await _projectRepository.GetProjectByIdAsync(projectId);
            if (project == null)
            {
                return new ApiResponse<ProjectMembersResponseDto>
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Status = false,
                    Message = "Không tìm thấy dự án",
                    Data = null!,
                    Errors = new List<string>()
                };
            }

            var isOwner = project.UserId == userId;
            if (!isOwner)
            {
                return new ApiResponse<ProjectMembersResponseDto>
                {
                    StatusCode = StatusCodes.Status403Forbidden,
                    Status = false,
                    Message = "Chỉ chủ dự án mới được mời thành viên",
                    Data = null!,
                    Errors = new List<string>()
                };
            }

            if (string.IsNullOrWhiteSpace(request.Email))
            {
                return new ApiResponse<ProjectMembersResponseDto>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Status = false,
                    Message = "Email không được để trống",
                    Data = null!,
                    Errors = new List<string>()
                };
            }
            var email = request.Email.Trim().ToLowerInvariant();
            var user = await _projectMemberRepository.GetUserByEmailAsync(email);

            if (user == null)
            {
                return new ApiResponse<ProjectMembersResponseDto>
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Status = false,
                    Message = "không tìm thấy người dùng",
                    Data = null!,
                    Errors = new List<string>()
                };
            }

            var memberUser = await _projectMemberRepository.IsMemberAsync(projectId, user.Id);

            if (memberUser)
            {
                return new ApiResponse<ProjectMembersResponseDto>
                {
                    StatusCode = StatusCodes.Status409Conflict,
                    Status = false,
                    Message = "Người này đã có trong dự án",
                    Data = null!,
                    Errors = new List<string>()
                };
            }

            var members = new ProjectManger
            {
                ProjectId = projectId,
                UserId = user.Id,
                Role = "Viewer"
            };

            await _projectMemberRepository.AddMemberAsync(members);

            return new ApiResponse<ProjectMembersResponseDto>
            {
                StatusCode = StatusCodes.Status200OK,
                Status = true,
                Message = "Đã thêm thành viên",
                Data = new ProjectMembersResponseDto
                {
                    Id = members.Id,
                    ProjectId = members.ProjectId,
                    UserId = members.UserId,
                    UserName = user.Name,
                },
                Errors = new List<string>()
            };
        }

        public async Task<ApiResponse<List<GetMemberResponseDTo>>> GetMemberAsync(int projectId, int userId)
        {
            var project = await _projectRepository.GetProjectByIdAsync(projectId);
            if (project == null)
            {
                return new ApiResponse<List<GetMemberResponseDTo>>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Status = false,
                    Message = "Không tìm thấy dự án",
                    Errors = new List<string>()
                };
            }

            var canAccess = await _projectRepository.CanAccessProjectAsync(projectId, userId);
            if (!canAccess)
            {
                return new ApiResponse<List<GetMemberResponseDTo>>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Status = false,
                    Message = "Bạn không có quyền truy cập dự án này",
                    Errors = new List<string>()
                };
            }

            var users = await _projectMemberRepository.GetProjectUsersAsync(projectId);
            if (!users.Any(u => u.Id == userId)) // any dùng để kiểm tra xem trong danh sách có ít nhất một phần tử thỏa mãn điều kiện hay không.
            {
                return new ApiResponse<List<GetMemberResponseDTo>>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Status = false,
                    Message = "Bạn không thuộc dự án này",
                    Errors = new List<string>()
                };
            }

            return new ApiResponse<List<GetMemberResponseDTo>>
            {
                StatusCode = StatusCodes.Status200OK,
                Status = true,
                Message = "Hiển thị đanh sách thành công",
                //Select(u => ...): duyệt từng User (đặt tên là u) và biến đổi nó thành một đối tượng khác
                //new GetMemberResponseDTo { Id = u.Id, Email = u.Email }: tạo DTO mới, chỉ copy Id và Email.
                Data = users.Select(u => new GetMemberResponseDTo
                {
                    Id = u.Id,
                    Email = u.Email,
                    Role = u.Role,
                    CreateAt = u.CreateAt,
                    UpdateAt = u.UpdateAt
                }).ToList()
            };
        }


        public async Task<ApiResponse<UpdateMemberRoleResponseDto>> UpdateMemberRoleAsync(int projectId, int memberId, int userId, UpdateMemberRoleRequestDto request)
        {
            var project = await _projectRepository.GetProjectByIdAsync(projectId);
            Console.WriteLine($"Project: {project?.Id}");
            if (project == null)
            {
                return new ApiResponse<UpdateMemberRoleResponseDto>
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Status = false,
                    Message = "Không tìm thấy project",
                    Data = null!,
                    Errors = new List<string>()
                };
            }
            if (project.UserId != userId)
            {
                return new ApiResponse<UpdateMemberRoleResponseDto>
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Status = false,
                    Message = "Phải là chủ dự án mới giao quyền thành viên",
                    Data = null!,
                    Errors = new List<string>()
                };
            }

            var member = await _projectMemberRepository.GetMemberByIdAsync(projectId, memberId);
            Console.WriteLine($"Member: {member?.Id}");
            if (member == null)
            {
                return new ApiResponse<UpdateMemberRoleResponseDto>
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Status = false,
                    Message = "không tìm thấy thành viên trong dựa án",
                    Data = null!,
                    Errors = new List<string>()
                };
            }

            //cập nhaajrt role
            if (request.Role != "Editor" && request.Role != "Viewer")
            {
                return new ApiResponse<UpdateMemberRoleResponseDto>
                {
                    StatusCode = 400,
                    Status = false,
                    Message = "Role không hợp lệ",
                    Data = null!,
                    Errors = new List<string> { "Chỉ chấp nhận Editor hoặc Viewer" }
                };
            }

            //cập nhật role
            member.Role = request.Role;

            await _projectMemberRepository.UpdateMemberAsync(member);
            return new ApiResponse<UpdateMemberRoleResponseDto>
            {
                StatusCode = StatusCodes.Status200OK,
                Status = true,
                Message = "Cập nhật Role thành công",
                Data = new UpdateMemberRoleResponseDto
                {
                    Role = member.Role,
                },
                Errors = new List<string>()
            };
        }

        // Xóa thành viên dự án
        public async Task<ApiResponse<object>> DeleteMemberAsync(
            int projectId,
            int memberId,
            int userId)
        {
            // Kiểm tra dự án
            var project = await _projectRepository.GetProjectByIdAsync(projectId);

            if (project == null)
            {
                return new ApiResponse<object>
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Status = false,
                    Message = "Không tìm thấy dự án",
                    Data = null!,
                    Errors = new List<string>()
                };
            }

            // Kiểm tra quyền chủ dự án
            if (project.UserId != userId)
            {
                return new ApiResponse<object>
                {
                    StatusCode = StatusCodes.Status403Forbidden,
                    Status = false,
                    Message = "Chỉ chủ dự án mới được xóa thành viên",
                    Data = null!,
                    Errors = new List<string>()
                };
            }

            // Tìm thành viên trong dự án
            var member = await _projectMemberRepository.GetMemberByIdAsync(projectId, memberId);

            if (member == null)
            {
                return new ApiResponse<object>
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Status = false,
                    Message = "Không tìm thấy thành viên trong dự án",
                    Data = null!,
                    Errors = new List<string>()
                };
            }

            // Xóa thành viên
            await _projectMemberRepository.DeleteMemberAsync(member);

            return new ApiResponse<object>
            {
                StatusCode = StatusCodes.Status200OK,
                Status = true,
                Message = "Xóa thành viên thành công",
                Data = null!,
                Errors = new List<string>()
            };
        }
    }
}
