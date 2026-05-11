using System.ComponentModel.DataAnnotations;

namespace RRM.MainWebSite.Models;

public sealed class CustomerAccountRequestModel
{
    [Required(ErrorMessage = "First name is required.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Business name is required.")]
    public string BusinessName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone is required.")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "A valid email address is required.")]
    [EmailAddress(ErrorMessage = "A valid email address is required.")]
    public string Email { get; set; } = string.Empty;

    public string BusinessDetails { get; set; } = string.Empty;

    public string Website { get; set; } = string.Empty;
}
