using Microsoft.AspNetCore.Mvc;
using ProductClientHub.API.Controllers.UseCases.Clients.Delete;
using ProductClientHub.API.Controllers.UseCases.Clients.GetAll;
using ProductClientHub.API.Controllers.UseCases.Clients.Register;
using ProductClientHub.API.Controllers.UseCases.Clients.Update;
using ProductClientHub.Communication.Requests;
using ProductClientHub.Communication.Responses;


namespace ProductClientHub.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ClientsController : ControllerBase
{
    [HttpPost] 
    [ProducesResponseType(typeof(ResponseShortClientJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorMessagesJson), StatusCodes.Status400BadRequest)]
    public IActionResult Register([FromBody] RequestClientJson request)
    
    {
            var useCase = new RegisterClientUseCase();

            var response = useCase.Execute(request);

            return Created(string.Empty, response);
    }

    [HttpPut]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorMessagesJson), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ResponseErrorMessagesJson), StatusCodes.Status400BadRequest)]
    public IActionResult Update([FromRoute] Guid id, [FromBody] RequestClientJson request)
    {
        var useCase = new UpdateClientUseCase();
        useCase.Execute(id, request);
        
        return NoContent();
    }

    [HttpGet]
    [ProducesResponseType(typeof(ResponseShortClientJson), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]

    public IActionResult GetAll()
    {
        var useCase = new GetAllClientsUseCase();
        
        var response = useCase.Execute();

        if (response.Clients.Count == 0) {
            return NoContent();
        }

        return Ok(response);
    }

    //[HttpGet("by-id")]
    // ou
    [HttpGet]
    [Route("{id}")]
    [ProducesResponseType(typeof(ResponseShortClientJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorMessagesJson), StatusCodes.Status404NotFound)]
    public IActionResult GetById([FromRoute] Guid id)
    {
        var useCase = new GetClientbyIdUseCase();

        var response = useCase.Execute(id);


        return Ok(response);
    }

    [HttpDelete]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorMessagesJson), StatusCodes.Status404NotFound)]

    public IActionResult Delete([FromRoute] Guid id)
    {
        var useCase = new DeleteClientUseCase();
        
        useCase.Execute(id);

        return NoContent();
    }
}
