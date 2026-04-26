using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Company.Function;

public class dfunc
{
    private readonly ILogger<dfunc> _logger;

    public dfunc(ILogger<dfunc> logger)
    {
        _logger = logger;
    }

    [Function("dfunc")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        return new OkObjectResult("Welcome to Azure Functions! This is a simple HTTP trigger function. This code is from Git");
    }
}
