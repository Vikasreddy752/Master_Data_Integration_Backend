using System;
using System.Text.Json;
using WinITTask.Data;
using WinITTask.Entity;
using WinITTask.Model.RequestBody;
using WinITTask.Model.ResponseBody;
using WinITTask.Services.Validations;

namespace WinITTask.Services
{
    public class CustomerServiceResult
    {
        public bool IsSuccess { get; set; }
        public string ReferenceId { get; set; }
        public string? Status { get; set; }
        public string? Message { get; set; }
        public ValidationFailureResponse? FailureResponse { get; set; }
    }

    public class CustomerService
    {
        private readonly Appdb _dbContext;

        public CustomerService(Appdb dbContext)
        {
            _dbContext = dbContext;
        }

        private static string GenerateReferenceId(string prefix)
        {
            var uuid = Guid.NewGuid().ToString("N").ToUpperInvariant();
            return $"{prefix}-{DateTime.UtcNow:yyyyMMdd}-{uuid}";
        }

        public async Task<CustomerServiceResult> CreateCustomerAsync(CustomerRequestBody request)
        {
            var referenceId = GenerateReferenceId("INGEST-C");

            var logEntry = new LogCustomerIngestion
            {
                ReferenceId = referenceId,
                CustomerPayload = JsonSerializer.Serialize(request),
                Status = "Received",
                ProcessStatus = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            await _dbContext.AddAsync(logEntry);
            await _dbContext.SaveChangesAsync();

            // Validate customer
            var validation = CustomerValidation.Validate(request);
            if (validation != null)
            {
                logEntry.Status = "Failure";
                logEntry.ProcessStatus = "ValidationFailed";
                logEntry.UpdatedAt = DateTime.UtcNow;

                _dbContext.Update(logEntry);
                await _dbContext.SaveChangesAsync();

                return new CustomerServiceResult
                {
                    IsSuccess = false,
                    ReferenceId = referenceId,
                    Status = "Failure",
                    Message = "Validation failed.",
                    FailureResponse = validation
                };
            }

            //  Valid request — queue or process here

            logEntry.Status = "Success";
            logEntry.ProcessStatus = "Queued";
            logEntry.UpdatedAt = DateTime.UtcNow;

            _dbContext.Update(logEntry);
            await _dbContext.SaveChangesAsync();

            
            return new CustomerServiceResult
            {
                IsSuccess = true,
                ReferenceId = referenceId,
                Status = "Success",
                Message = "Item ingestion accepted."
            };
        }
    }
}
