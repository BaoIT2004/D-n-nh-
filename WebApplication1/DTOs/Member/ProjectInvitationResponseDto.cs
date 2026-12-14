namespace WebApplication1.DTOs.ProjectInvitation;

public class ProjectInvitationResponseDto
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public int InvitedUserId { get; set; }
    public int InvitedByUserId { get; set; }
    public string? InvitedUserEmail { get; set; }
    public string? InvitedByUserEmail { get; set; }
    public string Status { get; set; } = "Pending";
}
