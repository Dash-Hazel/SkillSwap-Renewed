using SkillSwap.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SkillSwap.Models
{
    public class Skill
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(ValidationConstants.NameMaxLength)]
        public string NameOfSkill { get; set; } = null!;

        [Required]
        [MaxLength(ValidationConstants.SkillDescriptionMaxLength)]
        public string Description { get; set; } = null!;

        [Required]
        [Range(1, 10)]
        public int Proficiency { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [ForeignKey("UserId")]
        public User User { get; set; } = null!;
    }
}
