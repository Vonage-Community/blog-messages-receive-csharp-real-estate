using System.Text.Json; 
using Microsoft.AspNetCore.Mvc; 
 
namespace SalesLead.Controllers; 
 
[ApiController] 
[Route("webhooks")] 
public class WebhooksController : ControllerBase 
{ 
    [HttpPost("inbound-message")] 
    public IActionResult InboundMessage([FromBody] JsonElement payload) 
    { 
        // Demo only: inspect the callback payload in the console. 
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("INBOUND SMS: ==>");
        Console.WriteLine(payload.ToString());
        Console.ResetColor();
 
        // A 2xx response acknowledges receipt to Vonage. 
        return Ok(); 
    } 
}