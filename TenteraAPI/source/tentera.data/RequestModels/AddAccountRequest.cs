using System.ComponentModel.DataAnnotations;

namespace tentera.data.RequestModels
{
    public class AddAccountRequest
    {
        [Required]
        public required string Name { get; set; }
        [Required]
        public int ICNum { get; set; }
        [Required]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Invalid phone number")]
        public long MobNum { get; set; }
        [Required]
        [EmailAddress(ErrorMessage = "Invalid email")]
        public required string Email { get; set; }
    }
}