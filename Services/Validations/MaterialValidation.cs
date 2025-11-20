using WinITTask.Exceptions;
using WinITTask.Model.RequestBody;
using WinITTask.Model.ResponseBody;

namespace WinITTask.Services.Validations
{
    public static class MaterialValidation
    {
        public static ValidationFailureResponse? Validate(MaterialRequestBody dto)
        {
            if (dto == null || dto.Material == null)
            {
                return Failure("material", "Material payload is required.");
            }

            var m = dto.Material;
            var errors = new List<FieldError>();

            Require(m.ItemCode, nameof(m.ItemCode), errors);
            Require(m.ItemName, nameof(m.ItemName), errors);
            Require(m.SalesOrgCode, nameof(m.SalesOrgCode), errors);
            Require(m.BaseUom, nameof(m.BaseUom), errors);

            if (m.UomList == null || m.UomList.Count == 0)
            {
                errors.Add(new FieldError { Field = nameof(m.UomList), Reason = "At least one UOM entry is required." });
            }
            else
            {
                for (var i = 0; i < m.UomList.Count; i++)
                {
                    var uom = m.UomList[i];
                    var prefix = $"UomList[{i}]";
                    if (uom == null)
                    {
                        errors.Add(new FieldError { Field = prefix, Reason = "UOM entry cannot be null." });
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(uom.Uom))
                        errors.Add(new FieldError { Field = $"{prefix}.Uom", Reason = "UOM is required." });

                    if (uom.ConversionFactor <= 0)
                        errors.Add(new FieldError { Field = $"{prefix}.ConversionFactor", Reason = "ConversionFactor must be greater than zero." });
                }
            }

            return errors.Count == 0
                ? null
                : new ValidationFailureResponse { Status = "Failure", Message = "Validation failed for one or more fields.", ValidationErrors = errors };
        }
        private static void Require(string? value, string field, List<FieldError> errors)
        {
            if (string.IsNullOrWhiteSpace(value))
                errors.Add(new FieldError { Field = field, Reason = "Field is mandatory." });
        }

        private static ValidationFailureResponse Failure(string field, string reason) =>
            new ValidationFailureResponse
            {
                Status = "Failure",
                Message = "Validation failed for one or more fields.",
                ValidationErrors = new List<FieldError>
                {
                    new FieldError { Field = field, Reason = reason }
                }
            };
    }
}
            