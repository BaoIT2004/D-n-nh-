namespace WebApplication1.DTOs.ProjectInvitation;

public class ProjectInvitationResponseDto
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int InvitedUserId { get; set; }
    public int InvitedByUserId { get; set; }
    public string Status { get; set; } = "Pending";
}
