namespace Library_Shared.Base.Utils
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public List<string>? Errors { get; set; }
        public static ApiResponse<T> SuccessResponse(T? data, string message = "Success") => new ApiResponse<T> { Success = true, Message = message, Data = data };

        public static ApiResponse<T> FailResponse(string message) => new ApiResponse<T> { Success = false, Message = message };
        public static ApiResponse<T> FailResponse(string message, List<string>? errors) => new ApiResponse<T> { Success = false, Message = message, Errors = errors };

    }
}
