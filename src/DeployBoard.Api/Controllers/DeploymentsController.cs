using Microsoft.AspNetCore.Mvc;
namespace DeployBoard.Api.Controllers;
[ApiController][Route("api/[controller]")]
public class DeploymentsController : ControllerBase
{
    [HttpGet] public IActionResult Get() => Ok(new[] {
        new { name="api", ns="prod", replicas=3, ready=3, status="Healthy" },
        new { name="web", ns="prod", replicas=2, ready=2, status="Healthy" },
        new { name="worker", ns="prod", replicas=1, ready=0, status="Degraded" }});
}
