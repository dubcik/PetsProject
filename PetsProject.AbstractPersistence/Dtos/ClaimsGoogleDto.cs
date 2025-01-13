
namespace PetsProject.AbstractPersistence.Dtos
{
    public class ClaimsGoogleDto
    {
        public string Issuer { get; set; }
        public string OriginalIssuer { get; set; }
        public string Type { get; set; }
        public string Value { get; set; }
        public ClaimsGoogleDto(string issuer, string originalIssuer, string type, string value)
        {
            Issuer = issuer;
            OriginalIssuer = originalIssuer;
            Type = type;
            Value = value;
        }
    }
}
