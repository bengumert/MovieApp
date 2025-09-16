using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace MovieAppWeb.Validation
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public sealed class NoForbiddenWordsAttribute : ValidationAttribute
    {
        private readonly string[] _forbiddenWords;

        public NoForbiddenWordsAttribute(params string[] forbiddenWords)
        {
            _forbiddenWords = forbiddenWords?.Where(w => !string.IsNullOrWhiteSpace(w)).ToArray() ?? Array.Empty<string>();
            ErrorMessage = "Geçersiz ifade içeriyor.";
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is string text && _forbiddenWords.Length > 0)
            {
                foreach (var w in _forbiddenWords)
                {
                    if (text.Contains(w, StringComparison.OrdinalIgnoreCase))
                    {
                        return new ValidationResult(ErrorMessage);
                    }
                }
            }
            return ValidationResult.Success!;
        }
    }
}



