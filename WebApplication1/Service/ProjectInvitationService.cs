
using WebApplication1.DTOs.ApiResponse;
using WebApplication1.DTOs.ProjectInvitation;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Service
{
    public class ProjectInvitationService
    {
        private readonly ProjectInvitationRepository _projectInvitationRepository;
        private readonly ProjectRepository _projectRepository;
        private readonly ProjectMemberRepository _projectMemberRepository;

        public ProjectInvitationService(
            ProjectInvitationRepository projectInvitationRepository,
            ProjectRepository projectRepository,
            ProjectMemberRepository projectMemberRepository)
        {
            _projectInvitationRepository = projectInvitationRepository;
            _projectRepository = projectRepository;
            _projectMemberRepository = projectMemberRepository;
        }


        // gửi thông báo
        public async Task<ApiResponse<ProjectInvitationResponseDto>> AddMemberAsync(int projectId, int userId, ProjectInvitationRequestDto request)
        {
            //Kiểm tra dự án đúng hay không
            var project = await _projectRepository.GetProjectByIdAsync(projectId);
            if (project == null)
            {
                return new ApiResponse<ProjectInvitationResponseDto>
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Status = false,
                    Message = "không tìm thấy dự án",
                    Errors = new List<string>()
                };
            }

            if (string.IsNullOrWhiteSpace(request.Email))
            {
                return new ApiResponse<ProjectInvitationResponseDto>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Status = false,
                    Message = "Email không được để trống",
                    Errors = new List<string>()
                };
            }

            //Kiểm tra người dùng có phải chủ dự án hay không

            var isOwner = project.UserId == userId;
            if (!isOwner)
            {
                return new ApiResponse<ProjectInvitationResponseDto>
                {
                    StatusCode = StatusCodes.Status403Forbidden,
                    Status = false,
                    Message = "Bạn không phải là chủ dự án không thể thêm thành viên khác được",
                    Errors = new List<string>()
                };
            }
            var email = request.Email.Trim().ToLowerInvariant();
            //Kiểm tra mail có tồn tại không
            var user = await _projectMemberRepository.GetUserByEmailAsync(email);
            if (user == null)
            {
                return new ApiResponse<ProjectInvitationResponseDto>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Status = false,
                    Message = "Emali không tồn tại",
                    Errors = new List<string>()
                };
            }

            var memberUser = await _projectMemberRepository.IsMemberAsync(projectId, user.Id);
            if (memberUser)
            {
                return new ApiResponse<ProjectInvitationResponseDto>
                {
                    StatusCode = StatusCodes.Status409Conflict,
                    Status = false,
                    Message = "Người dùng đã là thành viên trong dự án"
                };
            }

            var hasPendingInvitation = await _projectInvitationRepository.HasPendingInvitationAsync(projectId, user.Id);

            if (hasPendingInvitation)
            {
                return new ApiResponse<ProjectInvitationResponseDto>
                {
                    StatusCode = StatusCodes.Status409Conflict,
                    Status = false,
                    Message = "Người dùng đã có lời mời đang chờ xử lý",
                    Data = null!,
                    Errors = new List<string>()
                };
            }

            var createdInvitation = await _projectInvitationRepository.AddMember(new ProjectInvitation
            {
                ProjectId = projectId,
                InvitedUserId = user.Id,
                InvitedByUserId = userId,
                Status = "Pending"
            });

            return new ApiResponse<ProjectInvitationResponseDto>
            {
                StatusCode = StatusCodes.Status201Created,
                Status = true,
                Message = "Đã gửi lời mời",
                Data = new ProjectInvitationResponseDto
                {
                    Id = createdInvitation.Id,
                    ProjectId = createdInvitation.ProjectId,
                    InvitedByUserId = createdInvitation.InvitedByUserId,
                    InvitedUserId = createdInvitation.InvitedUserId,
                    Status = createdInvitation.Status,
                },
                Errors = new List<string>()
            };
        }


        //Hiển thị lời mời thành công
        public async Task<ApiResponse<List<ProjectInvitationResponseDto>>> GetInvitationsAsync(int userId)
        {
            var invitations = await _projectInvitationRepository.GetInvitationsByUserIdAsync(userId);

            return new ApiResponse<List<ProjectInvitationResponseDto>>
            {
                StatusCode = StatusCodes.Status200OK,
                Status = true,
                Message = "Hiển thị lời mời thành công",
                Data = invitations.Select(invitation => new ProjectInvitationResponseDto
                {
                    Id = invitation.Id,
                    ProjectId = invitation.ProjectId,
                    ProjectName = invitation.Project?.nameProject ?? string.Empty,
                    InvitedUserId = invitation.InvitedUserId,
                    InvitedByUserId = invitation.InvitedByUserId,
                    InvitedUserEmail = invitation.InvitedUser?.Email,
                    InvitedByUserEmail = invitation.InvitedByUser?.Email,
                    Status = invitation.Status
                }).ToList(),
                Errors = new List<string>()
            };
        }

        // Chấp nhận lời mời
        public async Task<ApiResponse<ProjectInvitationResponseDto>> RespondToInvitationAsync(int userId, int invitationId, string status)
        {
            var invitation = await _projectInvitationRepository.GetIdByAsync(invitationId);
            if (invitation == null)
            {
                return new ApiResponse<ProjectInvitationResponseDto>
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Status = false,
                    Message = "Không tìm thấy lời mời",
                    Data = null!,
                    Errors = new List<string>()
                };
            }

            //Kiểm tra người dùng có nhận lời mời này không
            if (invitation.InvitedUserId != userId)
            {
                return new ApiResponse<ProjectInvitationResponseDto>
                {
                    StatusCode = StatusCodes.Status403Forbidden,
                    Status = false,
                    Message = "Bạn không được phép xử lý lời mời này",
                    Data = null!,
                    Errors = new List<string>()
                };
            }

            //kiểm tra trạng thái lời mời trước khi xử lý Accept hoặc Reject.
            if (invitation.Status != "Pending")
            {
                return new ApiResponse<ProjectInvitationResponseDto>
                {
                    StatusCode = StatusCodes.Status409Conflict,
                    Status = false,
                    Message = "Lời mời này đã được xử lý",
                    Data = null!,
                    Errors = new List<string>()
                };
            }


            //kiểm tra đúng trsngj thái không
            if (status != "Accepted" && status != "Rejected")
            {
                return new ApiResponse<ProjectInvitationResponseDto>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Status = false,
                    Message = "Trạng thái không hợp lệ",
                    Data = null!,
                    Errors = new List<string>()
                };
            }


            //nếu đồng ý thì lưu user
            if (status == "Accepted")
            {
                var isMember = await _projectMemberRepository
                    .IsMemberAsync(invitation.ProjectId, userId);

                if (!isMember)
                {
                    await _projectMemberRepository.AddMemberAsync(new ProjectManger
                    {
                        ProjectId = invitation.ProjectId,
                        UserId = userId,
                        Role = "Viewer"
                    });
                }
            }

            invitation.Status = status;
            await _projectInvitationRepository.UpdateAcceptInvitationAsync(invitation);

            return new ApiResponse<ProjectInvitationResponseDto>
            {
                StatusCode = StatusCodes.Status200OK,
                Status = true,
                Message = status == "Accepted"
                    ? "Đã chấp nhận lời mời"
                    : "Đã từ chối lời mời",
                Data = new ProjectInvitationResponseDto
                {
                    Id = invitation.Id,
                    ProjectId = invitation.ProjectId,
                    InvitedUserId = invitation.InvitedUserId,
                    InvitedByUserId = invitation.InvitedByUserId,
                    Status = invitation.Status
                },
                Errors = new List<string>()
            };
        }


    }
}
