using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PetsProject.Server.Dto;

namespace PetsProject.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseController : ControllerBase
    {
        protected readonly IMediator _mediator;

        protected BaseController(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected ActionResult<ApiResponse<T?>> ResponseQuery<T>(T data)
        {
            if (data == null)
            {
                return NotFound(new ApiResponse<T?>(default, "Not Found", false));
            }
            var responce = (data as ApiResponse<T?>) ?? new ApiResponse<T?>(data);
            if (!responce.Success) {
                return BadRequest(responce);
            }
            return Ok(responce);
        }


        protected ActionResult<ApiResponse<T?>> ResponseQuery<T>(
            T data, 
            string successMessage, 
            string notFoundMessage = "Not Found", 
            string badRequestMessage = "Bad Request")
        {
            if (data == null)
            {
                return NotFound(new ApiResponse<T?>(default, notFoundMessage, false));
            }

            var response = (data as ApiResponse<T?>) ?? new ApiResponse<T?>(data, successMessage, true);

            if (!response.Success)
            {
                return BadRequest(new ApiResponse<T?>(default, badRequestMessage, false));
            }

            return Ok(response);
        }


        protected ActionResult<ApiResponse<T?>> ResponseCommand<T>(T data)
        {
            var response = new ApiResponse<T?>(data);
            if (EqualityComparer<T?>.Default.Equals(data, default))
            {
                return BadRequest(new ApiResponse<T?>(data,"Unsuccessfull", false));
            }
            return Ok(response);
        }

        protected ActionResult<ApiResponse<T?>> Error<T>(string errorMessage, int statusCode = 400)
        {
            return StatusCode(statusCode, new ApiResponse<T?>(default, errorMessage, false));
        }
    }
}
