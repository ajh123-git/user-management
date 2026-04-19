using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models;

public class UserRequest : IValidatableObject
{
    [Required(ErrorMessage = "Name is required.")]
    public string? Name { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Email must be a valid email address.")]
    public string? Email { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Age must be greater than 0.")]
    public int Age { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrEmpty(Name) && string.IsNullOrWhiteSpace(Name))
        {
            yield return new ValidationResult("Name cannot be empty or whitespace.", new[] { nameof(Name) });
        }

        if (!string.IsNullOrEmpty(Email) && string.IsNullOrWhiteSpace(Email))
        {
            yield return new ValidationResult("Email cannot be empty or whitespace.", new[] { nameof(Email) });
        }
    }
}
