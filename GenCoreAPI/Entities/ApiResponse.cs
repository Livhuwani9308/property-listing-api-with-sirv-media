namespace GenCoreAPI.Entities
{
    public class ApiResponse<T>
    {
        public bool IsSuccess { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
    }

    public class ApiResponseWithToken<T> : ApiResponse<T>
    {
        public string Token { get; set; } = string.Empty;
    }
}