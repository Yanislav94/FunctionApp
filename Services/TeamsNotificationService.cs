using Microsoft.Graph;
using Azure.Identity;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Graph.Models;

namespace FunctionApp1.Services
{
    public class TeamsNotificationService : ITeamsNotificationService
    {
        private readonly GraphServiceClient _graphClient;

        public TeamsNotificationService()
        {
            // TODO: Replace with your Azure AD app registration details
            var clientId = "<YOUR-APP-ID>";
            var tenantId = "<YOUR-TENANT-ID>";
            var clientSecret = "<YOUR-CLIENT-SECRET>";

            var credential = new ClientSecretCredential(tenantId, clientId, clientSecret);
            _graphClient = new GraphServiceClient(credential);
        }

        public async Task SendMessage(string[] emails, string message)
        {
            foreach (var email in emails)
            {
                // Get the user by email
                var user = await _graphClient.Users[email].GetAsync();

                // Create a one-on-one chat
                var chat = await _graphClient.Chats.PostAsync(new Chat
                {
                    ChatType = ChatType.OneOnOne,
                    Members = new List<ConversationMember>
                {
                    new AadUserConversationMember
                    {
                        Roles = new List<string> { "owner" },
                        UserId = user.Id
                    }
                }
                });

                // Send the message
                await _graphClient.Chats[chat.Id].Messages.PostAsync(new ChatMessage
                {
                    Body = new ItemBody
                    {
                        Content = message
                    }
                });
            }
        }
    }
}
