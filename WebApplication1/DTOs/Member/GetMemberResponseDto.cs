namespace WebApplication1.DTOs.Member;


public class GetMemberResponseDTo
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = "Member";
    public DateTime? CreateAt { get; set; }
    public DateTime? UpdateAt { get; set; }
}
