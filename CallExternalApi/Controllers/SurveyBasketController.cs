using CallExternalApi.Clients.SurveyBasket;
using CallExternalApi.Contract.Auth;
using CallExternalApi.Contract.Filter;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CallExternalApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SurveyBasketController(ISurveyBasketClient surveyBasketClient) : ControllerBase
{
    private readonly ISurveyBasketClient _surveyBasketClient = surveyBasketClient;

    [HttpGet("polls")]

    public async Task<IActionResult> GetPolls ()
    {
        var polls = await _surveyBasketClient.GetPolls();

        return Ok(polls);
    }
    [HttpGet("polls/{id}")]

    public async Task<IActionResult> GetPoll([FromRoute] int id)
    {
        var poll = await _surveyBasketClient.GetPollById(id);
        if (poll is null)
            return NotFound();
         return Ok(poll);
    }
    [HttpGet("roles")]

    public async Task<IActionResult> GetRole([FromQuery] bool include)
    {
        var role = await _surveyBasketClient.GetRoles(include);
         return Ok(role);
    }
    [HttpGet("polls/{id}/questions")]

    public async Task<IActionResult> GetQuestion([FromRoute]int id , [FromQuery] RequestFilter filter)
    {
        var question = await _surveyBasketClient.GetQuestion(id,filter);
         return Ok(question);
    }

    [HttpPost("auth")]

    public async Task<IActionResult> AuthToken([FromBody] LoginRequest request)
    {
        var result = await _surveyBasketClient.AuthToken(request);
        return Ok(result);
    }
    [HttpPost("polls")]

    public async Task<IActionResult> CreatePolls([FromBody] RequestPoll request)
    {
        var result = await _surveyBasketClient.CreatePolls(request);
        return Ok(result);
    }
    [HttpPut("polls/{id}")]

    public async Task<IActionResult> UpdatePolls([FromRoute] int id ,[FromBody] RequestPoll request)
    {
        await _surveyBasketClient.UpdatePolls(id ,request);
        return NoContent();
    }
    [HttpDelete("polls/{id}")]

    public async Task<IActionResult> DeletePolls([FromRoute] int id )
    {
        await _surveyBasketClient.DeletePolls(id );
        return NoContent();
    }
}
