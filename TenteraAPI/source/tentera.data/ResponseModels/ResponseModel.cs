public class ResponseModel<T>
{
   
    public string Message { get; set; } = null!;
    public T? Data { get; set; }
    public int StatusCode { get; set; }

    private ResponseModel(int statusCode, string message, T? data = default)
    {
        StatusCode = statusCode;
        Message = message;
        Data = data;
    }

    // ✅ Success (200)
    public static ResponseModel<T> Success(T data, string message = "Success")
        => new(200, message, data);

    // ✅ Created (201)
    public static ResponseModel<T> Created(T data, string message = "Created successfully")
        => new(201, message, data);

    // ✅ Bad Request (400)
    public static ResponseModel<T> BadRequest(string message = "Bad request")
        => new(400, message);

    // ✅ Not Found (404)
    public static ResponseModel<T> NotFound(string message = "Not found")
        => new(404, message);

    // ✅ Internal Server Error (500)
    public static ResponseModel<T> Error(string message = "An unexpected error occurred")
        => new(500, message);
}