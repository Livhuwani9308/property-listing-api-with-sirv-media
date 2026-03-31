using GenCoreAPI.Entities;

namespace GenCoreAPI.Utilities
{
    public class ResponseHelper : IResponseHelper
    {
        public ApiResponse<T> Create<T>(bool isSuccess, int statusCode, string message, T? data)
        {
            return new ApiResponse<T>
            {
                IsSuccess = isSuccess,
                StatusCode = statusCode,
                Message = message,
                Data = data
            };
        }

        public ApiResponseWithToken<T> Create<T>(bool isSuccess, int statusCode, string message, T? data, string token)
        {
            return new ApiResponseWithToken<T>
            {
                IsSuccess = isSuccess,
                StatusCode = statusCode,
                Message = message,
                Data = data,
                Token = token
            };
        }
    }

    public interface IResponseHelper
    {
        ApiResponse<T> Create<T>(bool isSuccess, int statusCode, string message, T? data);
        ApiResponseWithToken<T> Create<T>(bool isSuccess, int statusCode, string message, T? data, string token);
    }
}
