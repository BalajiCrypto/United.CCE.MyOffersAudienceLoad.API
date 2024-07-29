
namespace United.CCE.MyOffersAudienceLoad.Provider;

public class AppSettings
{
    public PersonalizationDb PersonalizationDatabase { get; set; }
    public ServiceConfiguration ServiceConfiguration { get; set; }
    public string CORSOriginEndPoint { get; set; }
    public string SampleUploadDataS3URI { get; set; }

    public MyOffersS3UploadPath myOffersS3UploadPath { get; set; }
}

public class MyOffersS3UploadPath
{
    public string CustomerMyOffersHosting { get; set; }
    public string CustomerCouponsMyOffers { get; set; }
}

public class PersonalizationDb
{
    public string ConnectionString { get; set; } 
}

public class ServiceConfiguration
{
    public AWSS3Configuration AWSS3 { get; set; }
}
public class AWSS3Configuration
{
    public string BucketName { get; set; }

    public string ArnName { get; set; }
    public string RoleSessionName { get; set; }
}
