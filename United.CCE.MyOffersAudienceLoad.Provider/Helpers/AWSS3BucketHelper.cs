using Amazon.Runtime.Internal.Util;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.SecurityToken;
using Amazon.SecurityToken.Model;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options; 
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace United.CCE.MyOffersAudienceLoad.Provider.Helpers
{
    public interface IAWSS3BucketHelper
    {
        Task<Tuple<bool, string>> UploadFile(System.IO.Stream inputStream, string fileName);
        //Task<byte[]?> DownloadFile(string fileName);
        //Task<bool> CreateSubFolder();
    }
    public class AWSS3BucketHelper : IAWSS3BucketHelper
    {
        public IOptions<AppSettings> _appSettings { get; set; }
        private ILogger<AWSS3BucketHelper> _logger { get; set; }

        private IAmazonS3 _amazonS3Client { get; set; }

        public AWSS3BucketHelper(IOptions<AppSettings> appSettings,
            IAmazonS3 amazonS3Client, ILogger<AWSS3BucketHelper> logger)
        {
            _appSettings = appSettings;
            _logger = logger;
            _amazonS3Client = amazonS3Client;
        }
        public async Task<Tuple<bool, string>> UploadFile(System.IO.Stream inputStream, string fileName)
        {
            try
            {
                var chcs3 = new AmazonS3Client();
                //var cred = await GetTemporaryCredentialsAsync();
                //if (cred != null && cred.AccessKeyId != null && cred.SecretAccessKey != null && cred.SessionToken != null)
                //{cred.AccessKeyId, cred.SecretAccessKey, cred.SessionToken

                PutObjectRequest request = new PutObjectRequest()
                {
                    InputStream = inputStream,
                    BucketName = _appSettings.Value.ServiceConfiguration.AWSS3.BucketName,
                    Key = fileName,
                    //FilePath = "s3://" + _appSettings.Value.ServiceConfiguration.AWSS3.BucketName + "/" + fileName
                };
                _logger.LogInformation($"Uploading File Name - {fileName}");
                PutObjectResponse putObjectResponse = await chcs3.PutObjectAsync(request);
                _logger.LogInformation($"Posting file object into s3 bucket");
                //PutObjectResponse putObjectResponse = await _amazonS3Client.PutObjectAsync(request);
                string objResponse = System.Text.Json.JsonSerializer.Serialize(putObjectResponse);
                _logger.LogInformation($"Getting the response post uploading data into AWS S3 bucket - {objResponse}");
                if (putObjectResponse.HttpStatusCode == System.Net.HttpStatusCode.OK)
                {
                    _logger.LogInformation($"AWS S3 bucket uploading response - Success");
                    return Tuple.Create(true, "File Upload successfully to S3 bucket");
                }
                else
                {
                    _logger.LogInformation($"AWS S3 bucket uploading response - Failed");
                    return Tuple.Create(false, "File uploaded failed from server side");
                }
                //}
                //else
                //{
                //    _logger.LogInformation($"AWS S3 bucket uploading response - Failed - Generation of Access Token");
                //    return Tuple.Create(false, "Failed to Generate the Access Token for upload data");
                //}
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception occured at Uploading the data file in AWS S3 - {ex.Message} {Environment.NewLine} {ex.StackTrace}");
                return Tuple.Create(false, "File uploaded failed - Exception occured - check the logs");
            }
        }

        //public async Task<bool> CreateSubFolder()
        //{
        //    try
        //    {
        //        var chcs3 = new AmazonS3Client();
        //        //creating the sub folder under the s3 bucket location
        //        string folderPath = $"s3://ava-ccemyoffersaudienceload/SampleData/Test";
        //        PutObjectRequest request1 = new PutObjectRequest()
        //        {
        //            BucketName = _appSettings.Value.ServiceConfiguration.AWSS3.BucketName,
        //            Key = folderPath // <-- in S3 key represents a path
        //        };

        //        PutObjectResponse putObjectResponse = await chcs3.PutObjectAsync(request1);
        //        if (putObjectResponse.HttpStatusCode == System.Net.HttpStatusCode.OK)
        //        {
        //            _logger.LogInformation($"Sub-Folder created succcessfully in s3 bucket");
        //            return true;
        //        }
        //        else
        //        {
        //            _logger.LogInformation($"Sub-Folder creation failed in s3 bucket");
        //            return false;
        //        }
        //    }
        //    catch (Exception exception)
        //    {
        //        _logger.LogError($"Exception occured while creation of sub-folder in s3 bucket {exception.Message} {Environment.NewLine} {exception.StackTrace}");
        //        return false;
        //    } 
        //}

        //public async Task<byte[]?> DownloadFile(string fileName)
        //{
        //    try
        //    {
        //        //var cred = GetTemporaryCredentialsAsync().Result;
        //        //var chcs3 = new AmazonS3Client(cred.AccessKeyId, cred.SecretAccessKey, cred.SessionToken);
        //        string bucketName = _appSettings.Value.ServiceConfiguration.AWSS3.BucketName;
        //        GetObjectRequest getObjectRequest = new()
        //        {
        //            BucketName = bucketName,
        //            Key = fileName
        //        };
        //        //GetObjectResponse response = chcs3.GetObjectAsync(getObjectRequest).Result; 
        //        using GetObjectResponse objectResponse = await _amazonS3Client.GetObjectAsync(getObjectRequest);
        //        using MemoryStream ms = new();
        //        await objectResponse.ResponseStream.CopyToAsync(ms);

        //        return ms.ToArray();

        //    }
        //    catch (Exception exception)
        //    {
        //        _logger.LogError($"Exception occured in Downloading File from S3 Bucket {exception.Message} {Environment.NewLine} {exception.StackTrace}");
        //        return null;
        //    }
        //}
    }
}
