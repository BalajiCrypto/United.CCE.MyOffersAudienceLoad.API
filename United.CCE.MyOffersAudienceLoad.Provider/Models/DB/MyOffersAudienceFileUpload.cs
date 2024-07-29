using System;
using System.Collections.Generic;

namespace United.CCE.MyOffersAudienceLoad.Provider.Models.DB;

public partial class MyOffersAudienceFileUpload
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

    public virtual MyOffersAudienceFileUploadStatus? Status { get; set; }
    public IEnumerable<MyOffersAudienceType>? TargetAudienceType { get; set; }
    public int SelectedAudienceType { get; set; }
    public string? StatusFailedReason { get; set; }

}
