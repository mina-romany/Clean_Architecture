using FluentValidation.Results;

namespace Domain.Exceptions
{
    public sealed class CustomValidationException : Exception
    {
        public CustomValidationException() : base("One or more validation failures have occurred.")
        {
            Errors = new List<string>();
        }

        public CustomValidationException(IEnumerable<ValidationFailure> failures) : this()
        {
            Errors = failures.Select(e => e.ErrorMessage).ToList();
        }

        public List<string> Errors { get; }
    }
}
