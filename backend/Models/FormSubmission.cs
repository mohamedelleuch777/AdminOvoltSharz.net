using System.ComponentModel.DataAnnotations;

namespace AdminPanel.Models;

public class FormSubmission
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();
    
    [Required]
    [MaxLength(50)]
    public string Type { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "new";
    
    [MaxLength(10)]
    public string Priority { get; set; } = "normal";
    
    public string? AssigneeId { get; set; }
    
    [MaxLength(50)]
    public string Brand { get; set; } = string.Empty;
    
    public Dictionary<string, object> Data { get; set; } = new();
    
    public List<string> Attachments { get; set; } = new();
    
    public List<FormNote> Notes { get; set; } = new();
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class FormNote
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsPrivate { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}