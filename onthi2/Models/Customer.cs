using System.ComponentModel.DataAnnotations;

namespace onthi2.Models
{
    public class Customer
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is not empty")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters.")]
        public string? Name { get; set; }
        [Required(ErrorMessage = "Age is not empty")]
        [Range(18,60,ErrorMessage = "Age must be between 18 and 60.")]
        public int Age { get; set; }
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        public string? Email { get; set; }
        [Phone(ErrorMessage = "Invalid phone number format.")]
        public string? Phone { get; set; }
       
        public DateTime Birthday { get; set; }
    }
}
