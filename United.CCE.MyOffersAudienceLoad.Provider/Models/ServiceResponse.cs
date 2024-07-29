using System.Net;

namespace United.CCE.MyOffersAudienceLoad.Provider.Models
{
    public class ServiceResponse<T>
    {
        public T Data { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool Status { get; set; } = false;
        public HttpStatusCode StatusCode { get; set; }


    }
}
