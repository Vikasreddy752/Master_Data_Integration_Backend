using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using WinITTask.Exceptions;
using WinITTask.Model.RequestBody;
using WinITTask.Model.ResponseBody;
using WinITTask.Services;

namespace WinITTask.Controllers
{
    [ApiController]
    [Route("api/v1/items")]
    public class MaterialController : ControllerBase
    {
        private readonly MaterialService _materialService;

        public MaterialController(MaterialService materialService)
        {
            _materialService = materialService;
        }

        // POST /api/v1/items/ingest/item
        [HttpPost("ingest/item")]
        public async Task<IActionResult> IngestItem([FromBody] MaterialRequestBody request)
        {
            if (request == null)
            {
                return BadRequest(new ValidationFailureResponse
                {
                    Status = "Failure",
                    Message = "Request body is required.",
                    ValidationErrors = new List<FieldError>
                    {
                        new FieldError { Field = "request", Reason = "Request body is required." }
                    }
                });
            }

            var result = await _materialService.CreateItemAsync(request);

            if (result.IsSuccess)
            {
                var success = new SucessResponseCustomer
                {
                    Status = "Success",
                    Message = "Item ingestion accepted.",
                    ReferenceId = result.ReferenceId
                };

                return Accepted(success);
            }

            return BadRequest(result.FailureResponse);
        }
    }
}
