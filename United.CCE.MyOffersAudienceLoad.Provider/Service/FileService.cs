using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using United.CCE.MyOffersAudienceLoad.Provider.Helpers;
using United.CCE.MyOffersAudienceLoad.Provider.Models;

namespace United.CCE.MyOffersAudienceLoad.Provider.Service
{
    public interface IFileService
    {
        Task<ServiceResponse<Models.File>> UploadDataToAWSS3(System.IO.Stream formFile, Models.File file);

        //Task<byte[]?> DownloadFilesFromAWSS3();
        //Task<bool> CreateSubFolderInS3();
    }
    public class FileService : IFileService
    {
        private IAWSS3BucketHelper _awsS3BucketHelper { get; set; }
        private ILogger<FileService> _logger { get; set; }
        public IOptions<AppSettings> _appSettings { get; set; }
        public FileService(IOptions<AppSettings> appSettings, 
            IAWSS3BucketHelper aWSS3BucketHelper, 
            ILogger<FileService> logger)
        {
            _appSettings = appSettings;
            _awsS3BucketHelper = aWSS3BucketHelper;
            _logger = logger;
        }

        public async Task<ServiceResponse<Models.File>> UploadDataToAWSS3(System.IO.Stream formFile, Models.File file)
        {
            ServiceResponse<Models.File> serviceResponse = null;
            try
            {
                Tuple<bool, string> fileUploadResponse = await _awsS3BucketHelper.UploadFile(formFile, file.FileName);
                if (!fileUploadResponse.Item1)
                {
                    return new ServiceResponse<Models.File>()
                    {
                        Data = null, 
                        Message = fileUploadResponse.Item2,
                        Status = fileUploadResponse.Item1,
                        StatusCode = System.Net.HttpStatusCode.InternalServerError,
                    };
                }
                file.IsUploaded = fileUploadResponse.Item1;
                return new ServiceResponse<Models.File>()
                {
                    Data = file,
                    Message = fileUploadResponse.Item2,
                    Status = fileUploadResponse.Item1,
                    StatusCode = System.Net.HttpStatusCode.OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception occured while uploading the AWS S3 file - " + ex.Message + Environment.NewLine + ex.StackTrace);
                return new ServiceResponse<Models.File>()
                {
                    Data = null,
                    Message = "File Upload to S3 bucket failed",
                    Status = false
                };
            }

        }

        //public async Task<bool> CreateSubFolderInS3()
        //{
        //    return await _awsS3BucketHelper.CreateSubFolder();
        //}

        //public async Task<byte[]?> DownloadFilesFromAWSS3()
        //{
        //    byte[]? responseFile = null;
        //    try
        //    {
        //        string filePath = _appSettings.Value.SampleUploadDataS3URI;
        //        responseFile = await _awsS3BucketHelper.DownloadFile(filePath);
        //    }
        //    catch (Exception exception)
        //    {
        //        _logger.LogError($"Exception occured while downloading data from s3 bucket {exception.Message} {Environment.NewLine} {exception.StackTrace}");
        //    }
        //    return responseFile;
        //}
    }
}
