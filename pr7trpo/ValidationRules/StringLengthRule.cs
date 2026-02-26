using System.Globalization;
using System.Windows.Controls;

namespace pr7trpo.ValidationRules
{
    public class StringLengthRule : ValidationRule
    {
        public int MinLength { get; set; } = 0;
        public int MaxLength { get; set; } = int.MaxValue;

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString();
            if (input.Length < MinLength)
                return new ValidationResult(false, $"Минимальная длина: {MinLength} символов");
            if (input.Length > MaxLength)
                return new ValidationResult(false, $"Максимальная длина: {MaxLength} символов");
            return ValidationResult.ValidResult;
        }
    }
}