using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContosoDashboard.Models;

public class DocumentSharing
{
    [Key]
    public int DocumentSharingId { get; set; }

    [Required]
    public int DocumentId { get; set; }

    public int? UserId { get; set; }

    public int? ProjectId { get; set; }

    [Required]
    public int SharedByUserId { get; set; }

    public DateTime SharedDateUtc { get; set; } = DateTime.UtcNow;

    [ForeignKey("DocumentId")]
    public virtual Document Document { get; set; } = null!;

    [ForeignKey("UserId")]
    public virtual User? User { get; set; }

    [ForeignKey("ProjectId")]
    public virtual Project? Project { get; set; }

    [ForeignKey("SharedByUserId")]
    public virtual User SharedByUser { get; set; } = null!;
}
