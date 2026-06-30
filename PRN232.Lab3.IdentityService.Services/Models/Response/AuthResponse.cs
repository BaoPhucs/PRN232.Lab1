using System.Xml.Serialization;

namespace PRN232.Lab3.IdentityService.Services.Models.Response
{
    [XmlRoot("AuthResponse")]
    public class AuthResponse
    {
        public string AccessToken { get; set; } = "";
        public string RefreshToken { get; set; } = "";
        public int ExpiresIn { get; set; }
    }
}
