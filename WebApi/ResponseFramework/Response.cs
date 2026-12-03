using Azure;
using System.Net;
using static System.Net.WebRequestMethods;

namespace WebApi.ResponseFramework
{
    public  class Response<Tresult>:IResponse<Tresult>
    {
        public bool IsSuccessful { get; set; }
        public string? Message { get; set; }
        public string? ErrorMessage { get; set; }
        public Tresult? Result { get; set; }
        public HttpStatusCode HttpStatusCode { get; set; }

        public Response(Tresult result, bool isSuccessful, string? message, string? errorMessage, HttpStatusCode httpStatusCode)
        {
            Result = result;
            IsSuccessful = isSuccessful;
            Message = message;
            ErrorMessage = errorMessage;
            HttpStatusCode = httpStatusCode;
        }
        public  Response (Tresult result)
        {
            Result= result;
            if (result != null)
            {
                IsSuccessful = true;
                Message = "Operation successful";
                ErrorMessage = null;
                HttpStatusCode= HttpStatusCode.OK;
            }
            else
            {
                IsSuccessful = false;
                Message = null;
                ErrorMessage = "Operation failed";
                HttpStatusCode = HttpStatusCode.NotFound;
            }
        }

        // وقتی فقط پیام خطا می‌دیم
        public Response(string errorMessage, HttpStatusCode statusCode = HttpStatusCode.BadRequest)
        {
            Result = default;
            IsSuccessful = false;
            Message = null;
            ErrorMessage = errorMessage;
            HttpStatusCode = statusCode;
        }

    }
}
