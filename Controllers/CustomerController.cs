using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using WinITTask.Exceptions;
using WinITTask.Model;
using WinITTask.Model.RequestBody;
using WinITTask.Model.ResponseBody;
using WinITTask.Services;

namespace WinITTask.Controllers
{
    [ApiController]
    [Route("api/v1/coustomers")]
    public class CustomerController : ControllerBase
    {
        private readonly CustomerService _customerService;

        public CustomerController(CustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpPost("ingest")]
        [ProducesResponseType(typeof(SucessResponseCustomer), StatusCodes.Status202Accepted)]

        public async Task<IActionResult> Ingest([FromBody] CustomerRequestBody request)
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

            var result = await _customerService.CreateCustomerAsync(request);

            if (result.IsSuccess)
            {
                var success = new SucessResponseCustomer
                {
                    Status = "Success",
                    Message = "Customer data received and queued for processing.",
                    ReferenceId = result.ReferenceId
                };

                return Accepted(success);
            }

            return BadRequest(result.FailureResponse);
        }
    }
}