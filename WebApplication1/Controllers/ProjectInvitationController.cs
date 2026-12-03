

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs.ProjectInvitation;
using WebApplication1.Service;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class ProjectInvitationController : Controller
    {
        private readonly ProjectInvitationService _projectInvitationService;
        private readonly ProjectMemberService _projectMemberService;

        public ProjectInvitationController(
            ProjectInvitationService projectInvitationService,
            ProjectMemberService projectMemberService)
        {
            _projectInvitationService = projectInvitationService;
            _projectMemberService = projectMemberService;
        }

        //mời thành viên
        [HttpPost("projects/{projectId}/members")]
        [Authorize]
        public async Task<IActionResult> AddMember(int projectId, [FromBody] ProjectInvitationRequestDto request)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var response = await _projectInvitationService.AddMemberAsync(projectId, userId, request);
            return StatusCode(response.StatusCode, response);
        }

        //Hiển thị lời mời
        [HttpGet("invitations")]
        [Authorize]
        public async Task<IActionResult> GetInvitations()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var response = await _projectInvitationService.GetInvitationsAsync(userId);
            return StatusCode(response.StatusCode, response);
        }

        //chấp nhận lời mời
        [HttpPut("invitations/{invitationId}/accept")]
        [Authorize]
        public async Task<IActionResult> AcceptInvitation(int invitationId)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var response = await _projectInvitationService.RespondToInvitationAsync(userId, invitationId, "Accepted");
            return StatusCode(response.StatusCode, response);
        }

        //từ chối lời mời
        [HttpPut("invitations/{invitationId}/reject")]
        [Authorize]
        public async Task<IActionResult> RejectInvitation(int invitationId)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var response = await _projectInvitationService.RespondToInvitationAsync(userId, invitationId, "Rejected");
            return StatusCode(response.StatusCode, response);
        }


    }
}
