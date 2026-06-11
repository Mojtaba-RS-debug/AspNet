using AspNetMvcMonolithic.Frameworks.ResponsFrameworks.Contracts;
using System.Net;

namespace AspNetMvcMonolithic.Frameworks.ResponsFrameworks
{
    public class Response<T> : IResponse<T>
    {
        public Response(bool issuccessfull, HttpStatusCode status , string? message, T? value)
        {
            IsSuccessfull = issuccessfull;
            Status = status;
            Message = message;
            Value = value;
        }

        public bool IsSuccessfull { get; set; }
        public HttpStatusCode Status { get; set; }
        public string? Message { get; set; }
        public T? Value { get; set; }
    }
}
