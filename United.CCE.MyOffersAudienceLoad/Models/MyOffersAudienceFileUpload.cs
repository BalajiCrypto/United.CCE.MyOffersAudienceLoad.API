using System.ComponentModel.DataAnnotations;
using United.CCE.MyOffersAudienceLoad.API.Models;

namespace United.CCE.MyOffersAudienceLoad.Models
{
    public class MyOffersAudienceFileUpload
    {
        public int Id { get; set; }

        public string? OfferCode { get; set; } 
        public DateTime? OfferStartDate { get; set; } 
        public DateTime? OfferEndDate { get; set; }

        public string? FileName { get; set; }

        public int? StatusId { get; set; }

        public string? TargetTable { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? UpdatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public IFormFile? File { get; set; }

        public virtual MyOffersAudienceFileUploadStatus? Status { get; set; }
    }
}
