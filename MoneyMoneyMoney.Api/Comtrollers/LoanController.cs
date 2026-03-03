using Microsoft.AspNetCore.Mvc;
using MoneyMoneyMoney.Api.Models;

namespace MoneyMoneyMoney.Api.Comtrollers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoanController : ControllerBase
    {
        private readonly Services.LCService _lcService = new();

        [HttpPost("calculate")]
        public ActionResult<Models.LCResponse> Calculate([FromBody] LCRequest request)
        {
            try
            {
                var response = _lcService.Calculate(request);
                return Ok(response);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
