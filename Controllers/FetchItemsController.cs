using Microsoft.AspNetCore.Mvc;
using WinITTask.Data;

namespace WinITTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FetchItemsController : ControllerBase
    {
        private readonly Appdb dbContext;

        public FetchItemsController(Appdb _dbContext)
        {
            dbContext = _dbContext;
        }

        [HttpGet("customers")]
        public IActionResult getallCoustomers()
        {
            
            return(Ok (dbContext.LogItemIngestions.ToList()));

        }

        [HttpGet("items")]
        public IActionResult getallItems()
        {
            return(Ok(dbContext.logCustomers.ToList()));

        }
    }
}
