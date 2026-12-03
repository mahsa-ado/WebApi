using System.Net;

namespace WebApi.ResponseFramework
{
    public interface IResponse<Tresult>
    {
        bool IsSuccessful { get; set; }
        string? Message {  get; set; }
        string? ErrorMessage {  get; set; }
        Tresult? Result {  get; set; }
        HttpStatusCode HttpStatusCode { get; set; }

    }
}
