using System;
using System.Collections.Generic;

namespace United.CCE.MyOffersAudienceLoad.Provider.Models.DB;

public partial class MyOffersAudienceFileUploadStatus
{
    public int Id { get; set; }

    public string? StatusName { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<MyOffersAudienceFileUpload> MyOffersAudienceFileUploads { get; } = new List<MyOffersAudienceFileUpload>();
}
