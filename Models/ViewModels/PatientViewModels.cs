using System.ComponentModel.DataAnnotations;

namespace Clinic_System.Models.ViewModels;

public class PatientListItemViewModel
{
    public int Id { get; init; }

    public required string FullName { get; init; }

    public DateTime DateOfBirth { get; init; }

    public required string Gender { get; init; }

    public string? Phone { get; init; }

    public string? Email { get; init; }

    public DateTime RegisteredAt { get; init; }

    public int Age
    {
        get
        {
            var today = DateTime.Today;
            var age = today.Year - DateOfBirth.Year;
            if (DateOfBirth.Date > today.AddYears(-age))
            {
                age--;
            }

            return Math.Max(age, 0);
        }
    }

    public string Initials
    {
        get
        {
            var parts = FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length switch
            {
                0 => "?",
                1 => parts[0][..1].ToUpperInvariant(),
                _ => string.Concat(parts[0][..1], parts[^1][..1]).ToUpperInvariant()
            };
        }
    }
}

public class PatientListViewModel
{
    public IReadOnlyList<PatientListItemViewModel> Patients { get; init; } = [];

    public int TotalCount => Patients.Count;

    public int RegisteredThisMonth => Patients.Count(patient =>
        patient.RegisteredAt.Year == DateTime.Today.Year &&
        patient.RegisteredAt.Month == DateTime.Today.Month);
}

public class PatientFormViewModel
{
    [Required(ErrorMessage = "Enter the patient's full name.")]
    [StringLength(120, MinimumLength = 2)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Select a date of birth.")]
    [DataType(DataType.Date)]
    [Display(Name = "Date of birth")]
    public DateOnly? DateOfBirth { get; set; }

    [Required(ErrorMessage = "Select a gender.")]
    [StringLength(10)]
    [Display(Name = "Gender")]
    public string Gender { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter a phone number.")]
    [Phone(ErrorMessage = "Enter a valid phone number.")]
    [StringLength(20)]
    [Display(Name = "Phone")]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(100)]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [StringLength(250)]
    [Display(Name = "Address")]
    public string? Address { get; set; }
}
