using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace PRN232.Lab2.Services.Models.Response
{
    [XmlRoot("ApiResponse")]
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public T? Data { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Errors { get; set; }
    }
}
