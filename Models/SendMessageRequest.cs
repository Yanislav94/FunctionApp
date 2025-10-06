using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FunctionApp1.Models
{
    public class SendMessageRequest
    {
        [JsonPropertyName("emails")]
        public string[] Emails { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }
    }
}
