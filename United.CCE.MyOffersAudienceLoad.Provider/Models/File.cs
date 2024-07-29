using System.Net;
using System.Text.Json.Serialization;

namespace United.CCE.MyOffersAudienceLoad.Provider.Models
{
    public class File
    {
        [JsonPropertyName("offerCode")]
        public string? OfferCode { get; set; }
        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("fileName")]
        public string FileName { get; set; }

        [JsonPropertyName("fileSize")]
        public long FileSize { get; set; }

        [JsonPropertyName("fileExtension")]
        public object FileExtension { get; set; }

        [JsonPropertyName("isUploaded")]
        public bool IsUploaded { get; set; } 
         
    }
}
