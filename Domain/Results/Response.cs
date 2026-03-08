using System.Net;

namespace Domain.Results
{
    public class Response<T>
    {
        public HttpStatusCode StatusCode { get; set; }
        public bool Succeeded { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string>? Errors { get; set; }
        public T? Data { get; set; }

        public static Response<T> Success(T entity)
        {
            return new Response<T>()
            {
                Data = entity,
                StatusCode = HttpStatusCode.OK,
                Succeeded = true
            };
        }

        public static Response<T> BadRequest(string Message = null!)
        {
            return new Response<T>()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Succeeded = false,
                Message = Message == null! ? "Bad Request" : Message
            };
        }

        public static Response<T> NotFound(string Message = null!)
        {
            return new Response<T>()
            {
                StatusCode = HttpStatusCode.NotFound,
                Succeeded = false,
                Message = Message == null! ? "Not Found" : Message
            };
        }

        public static Response<T> Created(T entity, object Meta = null!)
        {
            return new Response<T>()
            {
                Data = entity,
                StatusCode = HttpStatusCode.Created,
                Succeeded = true,
                Message = "Added Successfully"
            };
        }

        public static Response<T> Deleted()
        {
            return new Response<T>()
            {
                StatusCode = HttpStatusCode.OK,
                Succeeded = true,
                Message = "Deleted Successfully"
            };
        }

        public static Response<T> Updated(T entity)
        {
            return new Response<T>()
            {
                Data = entity,
                StatusCode = HttpStatusCode.OK,
                Succeeded = true,
                Message = "Updated Successfully"
            };
        }
    }
}
