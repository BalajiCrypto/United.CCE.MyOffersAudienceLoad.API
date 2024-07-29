using United.CCE.MyOffersAudienceLoad.Models;

namespace United.CCE.MyOffersAudienceLoad.API.Models
{
    public class MyOffersAudienceFileUploadStatus
    {
        public int Id { get; set; }

        public string? StatusName { get; set; }

        public string? Description { get; set; }

        public virtual ICollection<MyOffersAudienceFileUpload> MyOffersAudienceFileUploads { get; } = new List<MyOffersAudienceFileUpload>();

    }
}
