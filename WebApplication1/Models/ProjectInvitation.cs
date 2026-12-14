namespace WebApplication1.Models;

public class ProjectInvitation : BaseEntity
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public newProject? Project { get; set; }
    public int InvitedUserId { get; set; }
    public User? InvitedUser { get; set; }
    public int InvitedByUserId { get; set; }
    public User? InvitedByUser { get; set; }
    public string Status { get; set; } = "Pending";

}
