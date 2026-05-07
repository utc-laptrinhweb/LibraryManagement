using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models.Validators;

/// <summary>
/// Custom validation attribute: kiểm tra giá trị năm không được lớn hơn năm hiện tại.
/// </summary>
public class MaxCurrentYearAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is int year)
        {
            if (year > DateTime.Now.Year)
            {
                return new ValidationResult(
                    ErrorMessage ?? $"Năm xuất bản không được lớn hơn năm hiện tại ({DateTime.Now.Year}).");
            }
        }

        return ValidationResult.Success;
    }
}
