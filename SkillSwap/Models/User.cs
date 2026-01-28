using SkillSwap.Common;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace SkillSwap.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]        
        [MaxLength(ValidationConstants.FirstNameMaxLength)]
        public string FirstName { get; set; }

        [Required]        
        [MaxLength(ValidationConstants.SecondNameMaxLength)]
        public string SecondName { get; set; }

        [Required]        
        [MaxLength(ValidationConstants.EmailMaxLength)]
        public string Email { get; set; }

        
        [MaxLength(ValidationConstants.PhoneNumberMaxLength)]        
        public string PhoneNumber { get; set; }
        [Required]

        
        public DateTime DateOfJoining { get; set; }


        // Navigation properties
        public ICollection<Skill> Skills { get; set; } = new List<Skill>();
        public ICollection <Request> Requests { get; set; } = new List<Request>();


    }
}
