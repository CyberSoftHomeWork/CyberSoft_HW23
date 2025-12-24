namespace CyberSoftHW_23.Models;


using System.ComponentModel.DataAnnotations;

public class CustomerContactModel
{
    [Required(ErrorMessage = "Full name is required")]
    [MinLength(3, ErrorMessage = "Full name must be at least 3 characters")]
    public string FullName { get; set; }

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Phone number is required")]
    [RegularExpression(@"^\d{10,12}$", ErrorMessage = "Phone number must be 10-12 digits")]
    public string PhoneNumber { get; set; }

    [MinLength(5, ErrorMessage = "Address must be at least 5 characters")]
    public string Address { get; set; }

    [Required(ErrorMessage = "Message is required")]
    [MinLength(10, ErrorMessage = "Message must be at least 10 characters")]
    public string Message { get; set; }

    [Required(ErrorMessage = "Please select a service")]
    public string SelectedService { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "You must agree to terms")]
    public bool AcceptTerms { get; set; }
}
