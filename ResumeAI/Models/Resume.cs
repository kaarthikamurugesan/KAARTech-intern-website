using System.ComponentModel.DataAnnotations;

namespace ResumeAI.Models
{
    public class Resume
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]

        [EmailAddress(ErrorMessage = "Enter a valid email address")]

        [RegularExpression(
        @"^[A-Za-z0-9._%+-]+@gmail\.com$",
        ErrorMessage = "Email must be in the format username@gmail.com")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Mobile number is required")]

        [RegularExpression(
            @"^[6-9]\d{9}$",
            ErrorMessage = "Enter a valid 10-digit mobile number")]
        public string Mobile { get; set; }

        [Required(ErrorMessage = "College name is required")]
        public string College { get; set; }

        public string? ResumeFile { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}