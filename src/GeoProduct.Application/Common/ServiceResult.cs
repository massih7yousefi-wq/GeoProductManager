namespace GeoProduct.Application.Common;

public class ServiceResult<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }

    public static ServiceResult<T> Ok(T data) =>
        new() { Success = true, Data = data };

    public static ServiceResult<T> Ok(string message, T data) =>
        new() { Success = true, Message = message, Data = data };

    public static ServiceResult<T> Fail(string message) =>
        new() { Success = false, Message = message };
}
//یک کلاس ساده برای برگرداندن
//نتیجه‌ی عملیات (موفق/ناموفق + پیام + داده).
//این باعث می‌شود Controllerها ساده بمانند
