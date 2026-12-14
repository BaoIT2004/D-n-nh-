namespace WebApplication1.DTOs.search;

public class SearchTaskResponseDto
{
    public int Id { get; set; }
    public string NameProject { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;

    public int UserId { get; set; }
    public string? CreatedByEmail { get; set; }
}
