
using System;
using System.Text.Json;
using System.Threading.Tasks;
using WinITTask.Data;
using WinITTask.Entity;
using WinITTask.Model.RequestBody;
using WinITTask.Model.ResponseBody;
using WinITTask.Services.Validations;

namespace WinITTask.Services
{
    public class MaterialServiceResult
    {
        public bool IsSuccess { get; }
        public string ReferenceId { get; }
        public ValidationFailureResponse? FailureResponse { get; }

        private MaterialServiceResult(bool isSuccess, string referenceId, ValidationFailureResponse? failure)
        {
            IsSuccess = isSuccess;
            ReferenceId = referenceId;
            FailureResponse = failure;
        }

        public static MaterialServiceResult Success(string referenceId) =>
            new MaterialServiceResult(true, referenceId, null);

        public static MaterialServiceResult FromFailure(string referenceId, ValidationFailureResponse failure) =>
            new MaterialServiceResult(false, referenceId, failure);
    }

    public class MaterialService
    {
        private readonly Appdb _dbContext;

        public MaterialService(Appdb dbContext)
        {
            _dbContext = dbContext;
        }

        private static string GenerateReferenceId(string prefix)
        {
            var uuid = Guid.NewGuid().ToString("N").ToUpperInvariant();
            return $"{prefix}-{DateTime.UtcNow:yyyyMMdd}-{uuid}";
        }

        public async Task<MaterialServiceResult> CreateItemAsync(MaterialRequestBody request)
        {
            var referenceId = GenerateReferenceId("INGEST-I");

            var logEntry = new LogItemIngestion
            {
                LogId = Guid.NewGuid(),
                RawPayload = JsonSerializer.Serialize(request),
                Status = "Received",
                ProcessStatus = "Pending",
                CreatedAt = DateTime.UtcNow
                // Note: LogItemIngestion has LogId as PK; ReferenceId not present on this entity
                // If you want to persist the generated referenceId in a column, add that property to the entity.
            };

            // persist initial receipt
            await _dbContext.LogItemIngestions.AddAsync(logEntry);
            await _dbContext.SaveChangesAsync();

            // validate
            var validation = MaterialValidation.Validate(request);
            if (validation != null)
            {
                logEntry.Status = "Failure";
                logEntry.ProcessStatus = "ValidationFailed";
                logEntry.UpdatedAt = DateTime.UtcNow;

                _dbContext.LogItemIngestions.Update(logEntry);
                await _dbContext.SaveChangesAsync();

                return MaterialServiceResult.FromFailure(referenceId, validation);
            }

            // TODO: enqueue/persist the valid material payload for processing

            logEntry.Status = "Success";
            logEntry.ProcessStatus = "Queued";
            logEntry.UpdatedAt = DateTime.UtcNow;

            _dbContext.LogItemIngestions.Update(logEntry);
            await _dbContext.SaveChangesAsync();

            return MaterialServiceResult.Success(referenceId);
        }
    }
}