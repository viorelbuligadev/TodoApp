using System.ComponentModel.DataAnnotations;

namespace TodoApp.Web.Models;

public class TodoItemViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Display(Name = "Completed")]
    public bool IsCompleted { get; set; }

    [Display(Name = "Priority")]
    public Priority Priority { get; set; } = Priority.Medium;

    [DataType(DataType.Date)]
    [Display(Name = "Due Date")]
    public DateTime? DueDate { get; set; } = DateTime.Today;

    public List<int> SelectedTagIds { get; set; } = new();

    public List<TagViewModel> AvailableTags { get; set; } = new();
}
