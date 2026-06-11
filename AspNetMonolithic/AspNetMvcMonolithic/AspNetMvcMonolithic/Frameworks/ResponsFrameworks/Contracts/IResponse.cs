using System.Net;

namespace AspNetMvcMonolithic.Frameworks.ResponsFrameworks.Contracts
{
    public interface IResponse<T>
    {
        bool IsSuccessfull { get; set; }
        HttpStatusCode Status { get; set; }
        string? Message { get; set; }
        T? Value { get; set; }

    }
}
