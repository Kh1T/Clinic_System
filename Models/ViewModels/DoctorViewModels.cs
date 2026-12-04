using System.ComponentModel.DataAnnotations;

namespace Clinic_System.Models.ViewModels;

public class DoctorListItemViewModel
{
    public int Id { get; init; }

    public required string FullName { get; init; }

    public required string Specialization { get; init; }

    public string? Email { get; init; }

    public string? Phone { get; init; }

    public bool IsActive { get; init; }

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

public class DoctorListViewModel
{
    public IReadOnlyList<DoctorListItemViewModel> Doctors { get; init; } = [];

    public int TotalCount => Doctors.Count;

    public int ActiveCount => Doctors.Count(doctor => doctor.IsActive);

    public int InactiveCount => TotalCount - ActiveCount;
}

public class DoctorFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Enter the doctor's full name.")]
    [StringLength(120, MinimumLength = 2)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Select a gender.")]
    [StringLength(10)]
    [Display(Name = "Gender")]
    public string Gender { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter a specialization.")]
    [StringLength(100)]
    [Display(Name = "Specialization")]
    public string Specialization { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(100)]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Enter a phone number.")]
    [Phone(ErrorMessage = "Enter a valid phone number.")]
    [StringLength(20)]
    [Display(Name = "Phone")]
    public string Phone { get; set; } = string.Empty;
}
