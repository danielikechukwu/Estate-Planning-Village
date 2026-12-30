namespace EstatePlanningVillage.DTOs
{
    public class ApiResponse<TData>
    {
        public bool Success { get; set; }

        public int StatusCode { get; set; }

        public string Message { get; set; }

        public TData? Data { get; set; }

        public object? Errors { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public static ApiResponse<TData> CreateResponse(bool success, int statusCode, string message, object? errors = null, TData? data = default)
        {
            return new ApiResponse<TData>
            {
                Success = success,
                StatusCode = statusCode,
                Message = message,
                Data = data,
                Errors = errors
            };
        }

        public static ApiResponse<TData> Ok(TData data, string message = "Request successful") => CreateResponse(true, 200, message, data: data);

        public static ApiResponse<TData> CreatedAt(TData data, string message) => CreateResponse(true, 201, message, data: data);

        public static ApiResponse<TData> NoContent(string message = "Operation completed successfully") => CreateResponse(true, 204, message);

        public static ApiResponse<TData> NotFound(string message = "Resource not found") => CreateResponse(false, 404, message);

        public static ApiResponse<TData> BadRequest(string message, object? errors = null) => CreateResponse(false, 400, message, errors: errors);

        public static ApiResponse<TData> Conflict(string message = "Resource conflict") => CreateResponse(false, 409, message);

        public static ApiResponse<TData> Error(int statusCode, string message, object? errors = null) => CreateResponse(false, statusCode, message, errors: errors);
    }
}
