using System.ComponentModel.DataAnnotations;

namespace _46_Regex
{
    public class Model
    {
        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters.")]
        // Allows alphanumeric and underscore, must start with a letter
        [RegularExpression(@"^[a-zA-Z][a-zA-Z0-9_]{2,49}$", ErrorMessage = "Username must start with a letter and contain only alphanumeric characters or underscore, 3-50 length.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid Email Address format.")] // Uses a built-in email regex validation
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long.")]
        // Requires at least one uppercase, one lowercase, one digit, one special char
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
            ErrorMessage = "Password must have at least one uppercase letter, one lowercase letter, one digit, and one special character (@$!%*?&).")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        // Simple US phone number format: (XXX) XXX-XXXX or XXX-XXX-XXXX
        [RegularExpression(@"^(\(\d{3}\)|\d{3})[-\s]?\d{3}[-\s]?\d{4}$",
            ErrorMessage = "Invalid Phone Number format. Use (XXX) XXX-XXXX or XXX-XXX-XXXX.")]
        public string PhoneNumber { get; set; } = string.Empty;
    }
}
