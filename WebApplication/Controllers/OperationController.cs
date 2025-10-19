using Microsoft.AspNetCore.Mvc;
using WebApplication.Models;
using WebApplication.Services;

namespace WebApplication.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OperationController : ControllerBase
    {
        private readonly ILogger<OperationController> _logger;
        private readonly IOperationService _operationService;

        public OperationController(ILogger<OperationController> logger, IOperationService operationService)
        {
            _logger = logger;
            _operationService = operationService;
        }

        [HttpGet(Name = "GetOperation")]
        public ActionResult<OperationResponse> Get([FromQuery] OperationType operationType, 
                                                  [FromQuery] decimal firstOperand, 
                                                  [FromQuery] decimal secondOperand)
        {
            try
            {
                _logger.LogInformation("Performing operation: {OperationType} on {FirstOperand} and {SecondOperand}", 
                                     operationType, firstOperand, secondOperand);

                var result = _operationService.PerformOperation(operationType, firstOperand, secondOperand);

                var response = new OperationResponse
                {
                    Success = true,
                    Data = new OperationData { Result = result }
                };

                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid operation type provided");
                
                var errorResponse = new OperationResponse
                {
                    Success = false,
                    Error = ex.Message
                };

                return BadRequest(errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred");
                
                var errorResponse = new OperationResponse
                {
                    Success = false,
                    Error = "An unexpected error occurred while processing your request"
                };

                return StatusCode(500, errorResponse);
            }
        }
    }
}
