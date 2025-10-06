using FunctionApp1.Models;
using FunctionApp1.Services;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace FunctionApp1.Functions
{
    public class SendTeamsNotificationFunction
    {
        private readonly ILogger<SendTeamsNotificationFunction> _logger;
        private readonly ITeamsNotificationService _notificationService;

        public SendTeamsNotificationFunction(
            ILogger<SendTeamsNotificationFunction> logger,
            ITeamsNotificationService notificationService)
        {
            _logger = logger;
            _notificationService = notificationService;
        }

        [Function("SendTeamsNotification")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
        {
            _logger.LogInformation("Processing SendTeamsNotification request.");

            // Read and deserialize request body
            var body = await new StreamReader(req.Body).ReadToEndAsync();
            var messageRequest = JsonSerializer.Deserialize<SendMessageRequest>(body);

            if (messageRequest == null || messageRequest.Emails.Length == 0)
            {
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Invalid request: missing emails or message.");
                return badResponse;
            }

            // Call the service
            await _notificationService.SendMessage(messageRequest.Emails, messageRequest.Message);

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteStringAsync("Message sent successfully!");
            return response;
        }
    }
}
