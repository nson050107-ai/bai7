using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace Mini_Project.Middlewares
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // ===== Ghi log request =====
            var time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var method = context.Request.Method;
            var path = context.Request.Path.ToString();

            Console.WriteLine($"[{time}] Method: {method} - Path: {path}");

            // ===== Chặn URL không hợp lệ =====
            if (path == "/Book/Detail/0" || path == "/Book/Detail/-1")
            {
                context.Response.StatusCode = 400;
                Console.WriteLine($"Status Code: {context.Response.StatusCode}");
                await context.Response.WriteAsync("Book id khong hop le");
                return;
            }

            try
            {
                // Chuyển request sang middleware / controller tiếp theo
                await _next(context);
            }
            catch (Exception ex)
            {
                // Nếu Controller phía sau bị crash (ví dụ lỗi dữ liệu Id = 9)
                // Khối catch này sẽ giữ ứng dụng không bị sập
                Console.WriteLine($"[ERROR] Pipeline phia sau bi loi: {ex.Message}");

                // Thay đổi status code thành 500 (Internal Server Error) nếu phản hồi chưa được gửi đi
                if (!context.Response.HasStarted)
                {
                    context.Response.StatusCode = 500;
                }
            }
            finally
            {
                // ===== Ghi log status code =====
                // Khối finally luông luôn chạy bất kể code phía trên thành công hay lỗi
                Console.WriteLine($"Status Code: {context.Response.StatusCode}");
            }
        }
    }
}