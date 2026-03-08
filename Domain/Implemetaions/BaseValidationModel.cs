using Domain.Exceptions;
using Domain.Interfaces;
using FluentValidation;

namespace Domain.Implemetaions
{
    public class BaseValidationModel<T> : IBaseValidationModel
    {
        public void Validate(object validator, IBaseValidationModel modelObj)
        {
            var instance = (IValidator<T>)validator;
            var result = instance.Validate((T)modelObj);

            if (!result.IsValid && result.Errors.Any())
            {
                throw new CustomValidationException(result.Errors);
            }
        }
    }
}