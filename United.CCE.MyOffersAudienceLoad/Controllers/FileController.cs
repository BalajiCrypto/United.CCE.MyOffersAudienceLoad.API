using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using United.CCE.MyOffersAudienceLoad.Provider.Models;
using United.CCE.MyOffersAudienceLoad.Provider.Repositary;
using United.CCE.MyOffersAudienceLoad.Provider.Service;
using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Options;
using United.CCE.MyOffersAudienceLoad.Provider;

namespace United.CCE.MyOffersAudienceLoad.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly IMyOffersAudienceFileUploadDataRepositary _myOffersAudienceFileUploadDataRepositary;
        private readonly IFileService _fileService;
        private ILogger<FileController> _logger;
        private IOptions<AppSettings> _appsettings;
        public FileController(IMyOffersAudienceFileUploadDataRepositary myOffersAudienceFileUploadDataRepositary,
            IFileService fileService,
            ILogger<FileController> logger,
            IOptions<AppSettings> appsettings)
        {
            _myOffersAudienceFileUploadDataRepositary = myOffersAudienceFileUploadDataRepositary;
            _fileService = fileService;
            _logger = logger;
            _appsettings = appsettings;
        }

        [Route("saveaudience")]
        [HttpPost]
        public async Task<IActionResult> SaveAudience([FromBody] Provider.Models.DB.MyOffersAudienceFileUpload myOffersAudienceFileUpload)
        {
            string targetTable = string.Empty;
            try
            {
                if (myOffersAudienceFileUpload != null)
                {
                    Provider.Models.File dataFile = new()
                    {
                        FileName = myOffersAudienceFileUpload.FileName.ToString(),
                        OfferCode = myOffersAudienceFileUpload.OfferCode
                    };


                    targetTable = myOffersAudienceFileUpload.SelectedAudienceType == Constants.MyOffersHostingAudienceType ? Constants.MyOffersHosting : myOffersAudienceFileUpload.SelectedAudienceType == Constants.CouponsMyOffersAudienceType ? Constants.CouponsMyOffers : "";
                    Provider.Models.DB.MyOffersAudienceFileUpload myOffersAudienceFile = new()
                    {
                        FileName = myOffersAudienceFileUpload.FileName,
                        OfferCode = myOffersAudienceFileUpload?.OfferCode,
                        OfferStartDate = myOffersAudienceFileUpload?.OfferStartDate,
                        OfferEndDate = myOffersAudienceFileUpload?.OfferEndDate,
                        TargetTable = targetTable,
                        CreatedBy = myOffersAudienceFileUpload?.CreatedBy,
                        UpdatedBy = myOffersAudienceFileUpload?.UpdatedBy,
                        StatusId = myOffersAudienceFileUpload?.StatusId,
                        SelectedAudienceType = (int)(myOffersAudienceFileUpload?.SelectedAudienceType),
                        CreatedDate = DateTime.Now
                    };

                    string saveAudienceResponse = await _myOffersAudienceFileUploadDataRepositary.AddMyOffersAudienceFileUpload(myOffersAudienceFile);
                    if (!string.IsNullOrEmpty(saveAudienceResponse) && saveAudienceResponse == "Success")
                    {
                        var response = new ServiceResponse<Provider.Models.File>()
                        {
                            Data = dataFile,
                            Message = "Audience File data entry saved successfully",
                            Status = true,
                            StatusCode = System.Net.HttpStatusCode.OK
                        };
                        return Ok(response);
                    }
                    else if (!string.IsNullOrEmpty(saveAudienceResponse) && (saveAudienceResponse == "Duplicate" || saveAudienceResponse == "Failed"))
                    {
                        var response = new ServiceResponse<Provider.Models.File>()
                        {
                            Data = dataFile,
                            Message = saveAudienceResponse == "Duplicate" ? "Duplicate Audience File Data found from database" : "Failed to Upload Data",
                            Status = false,
                            StatusCode = System.Net.HttpStatusCode.UnprocessableEntity
                        };
                        return Ok(response);
                    }
                }
                return Ok(new ServiceResponse<Provider.Models.File>()
                {
                    Data = null,
                    Message = "Audience File Saving - Data not found",
                    Status = false,
                    StatusCode = System.Net.HttpStatusCode.NotFound
                });

            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception occured in File Controller - SaveAudience method - {ex.Message}{Environment.NewLine} {ex.StackTrace}");
                return Ok(new ServiceResponse<Provider.Models.File>()
                {
                    Data = null,
                    Message = "Saving data failed to save in mySQL database",
                    Status = false,
                    StatusCode = HttpStatusCode.InternalServerError
                });

            }
        }

        [Route("upload")]
        [HttpPost, DisableRequestSizeLimit]
        [RequestFormLimits(MultipartBodyLengthLimit = 2097152000)]
        [RequestSizeLimit(2097152000)]
        public async Task<IActionResult> Upload(IFormFile audienceFile)
        {
            try
            {
                if (audienceFile != null)
                {
                    string fileExtension = Path.GetExtension(audienceFile.FileName);
                    string fileNameOriginal = string.Empty;
                    string _fileName = string.Empty;
                    _fileName = $"{audienceFile.FileName.Replace(fileExtension, ":")}{DateTime.Now.ToString("yyyyMMddHHmmss")}{fileExtension}";
                    //fileNameOriginal = myOffersAudienceFileUpload?.OfferCode + "/" + "Input" + "/" + _fileName;
                    if (HttpContext.Request.Form.Keys.ToList()[1].ToString() == Constants.MyOffersHostingAudienceType.ToString())//audienceFile.FileName.ToLower().StartsWith("customermyoffershosting"))
                        fileNameOriginal = _appsettings.Value.myOffersS3UploadPath.CustomerMyOffersHosting + _fileName;
                    else if (HttpContext.Request.Form.Keys.ToList()[1].ToString() == Constants.CouponsMyOffersAudienceType.ToString())//audienceFile.FileName.ToLower().StartsWith("customercouponsmyoffers"))
                        fileNameOriginal = _appsettings.Value.myOffersS3UploadPath.CustomerCouponsMyOffers + _fileName;


                    Provider.Models.File dataFile = new()
                    {
                        FileName = fileNameOriginal,
                        FileExtension = fileExtension,
                        FileSize = audienceFile.Length,
                        Type = audienceFile.ContentType,
                    };
                    _logger.LogInformation($"Uploading AWS S3 Bucket dat object  - {JsonSerializer.Serialize(dataFile)}");
                    //Uploading data into AWS s3 bucket
                    var response = await _fileService.UploadDataToAWSS3(audienceFile.OpenReadStream(), dataFile);

                    //var response = new ServiceResponse<Provider.Models.File>()
                    //{
                    //    Data = dataFile,
                    //    Message = "File Upload successfully to S3 bucket",
                    //    Status = true,
                    //    StatusCode = System.Net.HttpStatusCode.OK
                    //};

                    if (response.Status)
                        return Ok(response);
                    else
                        return new JsonResult(response);

                }
                return Ok(new ServiceResponse<Provider.Models.File>()
                {
                    Data = null,
                    Message = "File Upload to S3 bucket failed - file not found",
                    Status = false,
                    StatusCode = System.Net.HttpStatusCode.NotFound
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception occured in File Controller - Upload method - {ex.Message}{Environment.NewLine} {ex.StackTrace}");
                return Ok(new ServiceResponse<Provider.Models.File>()
                {
                    Data = null,
                    Message = "File Upload to S3 bucket failed",
                    Status = false,
                    StatusCode = System.Net.HttpStatusCode.InternalServerError
                });
            }
        }

        [HttpGet]
        [Route("load")]
        [EnableCors("AllowOrigin")]
        public async Task<IActionResult> LoadData()
        {
            return Ok(await _myOffersAudienceFileUploadDataRepositary.GetMyOffersAudienceFileUploads());
        }

        [HttpPost]
        [Route("load")]
        [EnableCors("AllowOrigin")]
        public async Task<IActionResult> LoadData(string userName)
        {
            //if (string.IsNullOrEmpty(userName))
            //{
            //    bool response = await _fileService.CreateSubFolderInS3();
            //    if (response)
            //        _logger.LogInformation($"Sub-Folder created successfully");
            //    else
            //        _logger.LogInformation($"Sub-Folder creation failed");
            //}    
            return Ok(await _myOffersAudienceFileUploadDataRepositary.GetMyOffersAudienceFileUploadsByUser(userName));
        }

        //[Route("downloadsamplefiles")]
        //[EnableCors("AllowOrigin")]
        //public async Task<byte[]?> DownloadSampleFilesFromS3()
        //{
        //    return await _fileService.DownloadFilesFromAWSS3();
        //}
    }
}
