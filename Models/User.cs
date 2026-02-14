using System.ComponentModel.DataAnnotations;

namespace UserCrudApiDotNet.Models
{
    public class User
    {
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
