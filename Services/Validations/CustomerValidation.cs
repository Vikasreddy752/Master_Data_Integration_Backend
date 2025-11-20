using System.ComponentModel.DataAnnotations;
using WinITTask.Exceptions;
using WinITTask.Model.RequestBody;
using WinITTask.Model.ResponseBody;

namespace WinITTask.Services.Validations
{
    public static class CustomerValidation
    {
        public static ValidationFailureResponse? Validate(CustomerRequestBody dto)
        {
            if (dto == null)
            {
                return Failure("customer", "Customer payload is required.");
            }

            var errors = new List<FieldError>();

            Require(dto.CustomerCode, nameof(dto.CustomerCode), errors);
            Require(dto.CustomerName, nameof(dto.CustomerName), errors);
            Require(dto.ContactNo, nameof(dto.ContactNo), errors);
            Require(dto.Email, nameof(dto.Email), errors);
            Require(dto.CityCode, nameof(dto.CityCode), errors);
            Require(dto.CityName, nameof(dto.CityName), errors);
            Require(dto.RegionCode, nameof(dto.RegionCode), errors);
            Require(dto.RegionName, nameof(dto.RegionName), errors);
            Require(dto.CustomerType, nameof(dto.CustomerType), errors);
            if (!string.IsNullOrWhiteSpace(dto.Email) &&
                !new EmailAddressAttribute().IsValid(dto.Email))
            {
                errors.Add(new FieldError { Field = nameof(dto.Email), Reason = "Invalid email format." });
            }

            if (dto.CreditLimit <= 0 && !IsCash(dto.CustomerType))
            {
                errors.Add(new FieldError { Field = nameof(dto.CreditLimit), Reason = "Must be greater than zero for non-CASH customers." });
            }

            if (dto.CreditDays <= 0 && !IsCash(dto.CustomerType))
            {
                errors.Add(new FieldError { Field = nameof(dto.CreditDays), Reason = "Must be greater than zero for non-CASH customers." });
            }

            return errors.Count == 0
                ? null
                : new ValidationFailureResponse { ValidationErrors = errors };
        }
             private static bool IsCash(string? customerType) =>
            string.Equals(customerType, "CASH", StringComparison.OrdinalIgnoreCase);

        private static ValidationFailureResponse Failure(string field, string reason) =>
            new ValidationFailureResponse
            {
                ValidationErrors = new List<FieldError>
                {
                    new FieldError { Field = field, Reason = reason }
                }
            };
    

        private static void Require(string? value, string field, List<FieldError> errors)
        {
            if (string.IsNullOrWhiteSpace(value))
                errors.Add(new FieldError { Field = field, Reason = "Field is mandatory." });
        }

    }
}
