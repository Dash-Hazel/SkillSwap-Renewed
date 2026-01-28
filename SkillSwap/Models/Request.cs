using Microsoft.Extensions.Diagnostics.HealthChecks;
using SkillSwap.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SkillSwap.Models
{
    public class Request
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(ValidationConstants.TitleMaxLength)]
        public string Title { get; set; } = null!;

        [Required]
        [MaxLength(ValidationConstants.RequestDescriptionMaxLength)]
        public string Description { get; set; } = null!;

        public DateTime TimeOfCreation { get; set;}

        [Required]
        public int SkillId { get; set; }

        [Required]
        public int RequesterId { get; set; }

        [Required]
        [ForeignKey("SkillId")]
        public Skill RequiredSkill { get; set; } = null!;

        [Required]
        [ForeignKey("RequesterId")]
        public User Requester { get; set; } = null!;
    }
}
