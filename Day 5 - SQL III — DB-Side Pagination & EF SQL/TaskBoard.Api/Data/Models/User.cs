using System.ComponentModel.DataAnnotations;

namespace TaskBoard.Api.Models;

public class User
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public ICollection<TaskItem> TaskItems { get; set; } = new List<TaskItem>();
}
