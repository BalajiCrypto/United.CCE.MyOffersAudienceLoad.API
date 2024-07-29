using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using United.CCE.MyOffersAudienceLoad.Provider.DbContexts;
using United.CCE.MyOffersAudienceLoad.Provider.Models.DB;

namespace United.CCE.MyOffersAudienceLoad.Provider.Repositary
{
    public interface IMyOffersAudienceFileUploadDataRepositary
    {
        Task<IEnumerable<MyOffersAudienceFileUpload>> GetMyOffersAudienceFileUploads();

        Task<IEnumerable<MyOffersAudienceFileUpload>> GetMyOffersAudienceFileUploadsByUser(string userName);
        Task<string> AddMyOffersAudienceFileUpload(MyOffersAudienceFileUpload myOffersAudienceFileUpload);
    }

    public class MyOffersAudienceFileUploadDataRepositary : IMyOffersAudienceFileUploadDataRepositary
    {
        ILogger<MyOffersAudienceFileUploadDataRepositary> _logger;
        private PersonalizationContext _personalizationContext;
        public MyOffersAudienceFileUploadDataRepositary(PersonalizationContext personalizationContext,
            ILogger<MyOffersAudienceFileUploadDataRepositary> logger)
        {
            _logger = logger;
            _personalizationContext = personalizationContext;
        }

        public async Task<string> AddMyOffersAudienceFileUpload(MyOffersAudienceFileUpload myOffersAudienceFileUpload)
        {
            string fileUploadResult = string.Empty;
            try
            {
                //checking the Existing upload record is available or not
                MyOffersAudienceFileUpload? existingMyOffersAudienceFileUpload = (from audienceFileUpload in _personalizationContext.MyOffersAudienceFileUploads
                                                                                  where audienceFileUpload.OfferCode == myOffersAudienceFileUpload.OfferCode
                                                                                  && audienceFileUpload.OfferStartDate == myOffersAudienceFileUpload.OfferStartDate
                                                                                  && audienceFileUpload.OfferEndDate == myOffersAudienceFileUpload.OfferEndDate
                                                                                  && audienceFileUpload.FileName == myOffersAudienceFileUpload.FileName
                                                                                  && audienceFileUpload.TargetTable == myOffersAudienceFileUpload.TargetTable
                                                                                  select audienceFileUpload).FirstOrDefault<MyOffersAudienceFileUpload>();
                if (existingMyOffersAudienceFileUpload == null)
                {
                    _personalizationContext.MyOffersAudienceFileUploads.Add(myOffersAudienceFileUpload);
                    _personalizationContext.Entry<MyOffersAudienceFileUpload>(myOffersAudienceFileUpload).State = EntityState.Added;
                    await _personalizationContext.SaveChangesAsync();
                    _logger.LogInformation($"My Offer Audience File Upload data inserted in mySql Database");
                    fileUploadResult = "Success";
                }
                else
                    fileUploadResult = "Duplicate";
                return await Task.FromResult(fileUploadResult);
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured by Adding MyOffersAudienceFileUpload - " + ex.Message + Environment.NewLine + ex.StackTrace);
                fileUploadResult = "Failed";
                return await Task.FromResult(fileUploadResult);
            }
        }
        public async Task<IEnumerable<MyOffersAudienceFileUpload>> GetMyOffersAudienceFileUploads()
        {
            try
            {
                return await (from offerFileUpload in _personalizationContext.MyOffersAudienceFileUploads
                              join offerFileUploadStatus in _personalizationContext.MyOffersAudienceFileUploadStatuses
                              on offerFileUpload.StatusId equals offerFileUploadStatus.Id
                              select new MyOffersAudienceFileUpload()
                              {
                                  Status = offerFileUploadStatus,
                                  Id = offerFileUpload.Id,
                                  OfferCode = offerFileUpload.OfferCode,
                                  OfferStartDate = offerFileUpload.OfferStartDate,
                                  OfferEndDate = offerFileUpload.OfferEndDate,
                                  FileName = offerFileUpload.FileName,
                                  StatusId = offerFileUpload.StatusId,
                                  TargetTable = offerFileUpload.TargetTable,
                                  SelectedAudienceType = offerFileUpload.SelectedAudienceType,
                                  StatusFailedReason = offerFileUpload.StatusFailedReason,
                                  CreatedBy = offerFileUpload.CreatedBy,
                                  CreatedDate = offerFileUpload.CreatedDate,
                                  UpdatedBy = offerFileUpload.UpdatedBy,
                                  UpdatedDate = offerFileUpload.UpdatedDate
                              }).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured by getting GetMyOffersAudienceFileUploads - " + ex.Message + Environment.NewLine + ex.StackTrace);
                return null;
            }
        }

        public async Task<IEnumerable<MyOffersAudienceFileUpload>> GetMyOffersAudienceFileUploadsByUser(string userName)
        {
            try
            {
                if (!string.IsNullOrEmpty(userName))
                {
                    return await (from offerFileUpload in _personalizationContext.MyOffersAudienceFileUploads
                                  join offerFileUploadStatus in _personalizationContext.MyOffersAudienceFileUploadStatuses
                                  on offerFileUpload.StatusId equals offerFileUploadStatus.Id
                                  where offerFileUpload.CreatedBy == userName || offerFileUpload.UpdatedBy == userName
                                  select new MyOffersAudienceFileUpload()
                                  {
                                      Status = offerFileUploadStatus,
                                      Id = offerFileUpload.Id,
                                      OfferCode = offerFileUpload.OfferCode,
                                      OfferStartDate = offerFileUpload.OfferStartDate,
                                      OfferEndDate = offerFileUpload.OfferEndDate,
                                      FileName = offerFileUpload.FileName,
                                      StatusId = offerFileUpload.StatusId,
                                      TargetTable = offerFileUpload.TargetTable,
                                      StatusFailedReason = offerFileUpload.StatusFailedReason,
                                      CreatedBy = offerFileUpload.CreatedBy,
                                      CreatedDate = offerFileUpload.CreatedDate,
                                      UpdatedBy = offerFileUpload.UpdatedBy,
                                      UpdatedDate = offerFileUpload.UpdatedDate
                                  }).ToListAsync();
                }
                else
                { 
                    return await (from offerFileUpload in _personalizationContext.MyOffersAudienceFileUploads
                                  join offerFileUploadStatus in _personalizationContext.MyOffersAudienceFileUploadStatuses
                                  on offerFileUpload.StatusId equals offerFileUploadStatus.Id
                                  select new MyOffersAudienceFileUpload()
                                  {
                                      Status = offerFileUploadStatus,
                                      Id = offerFileUpload.Id,
                                      OfferCode = offerFileUpload.OfferCode,
                                      OfferStartDate = offerFileUpload.OfferStartDate,
                                      OfferEndDate = offerFileUpload.OfferEndDate,
                                      FileName = offerFileUpload.FileName,
                                      StatusId = offerFileUpload.StatusId,
                                      TargetTable = offerFileUpload.TargetTable,
                                      SelectedAudienceType = offerFileUpload.SelectedAudienceType,
                                      StatusFailedReason = offerFileUpload.StatusFailedReason,
                                      CreatedBy = offerFileUpload.CreatedBy,
                                      CreatedDate = offerFileUpload.CreatedDate,
                                      UpdatedBy = offerFileUpload.UpdatedBy,
                                      UpdatedDate = offerFileUpload.UpdatedDate
                                  }).ToListAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured by getting GetMyOffersAudienceFileUploadsByUser - " + ex.Message + Environment.NewLine + ex.StackTrace);
                return null;
            }
        }
    }
}
