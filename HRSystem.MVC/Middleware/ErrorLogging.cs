    public class ErrorLogging
    {
        private readonly RequestDelegate _next;
        private readonly IHttpClientFactory _httpClientFactory;

        public ErrorLogging(RequestDelegate next, IHttpClientFactory httpClientFactory)
        {
            _next = next;
            _httpClientFactory = httpClientFactory;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context); // Proceed to the next middleware
            }
            catch (Exception ex)
            {
                await LogErrorToWebApiAsync(ex, context);
                throw; // Re-throw the exception after logging
            }
        }

        private async Task LogErrorToWebApiAsync(Exception ex, HttpContext context)
        {
            var client = _httpClientFactory.CreateClient();

            var error = new
            {
                Message = ex.Message,
                StackTrace = ex.StackTrace,
                Source = ex.Source,
                Timestamp = DateTime.UtcNow,
                UserName = context.User.Identity?.Name ?? "Anonymous"
            };

            var apiUrl = "http://localhost:5000/api/errorlog"; // Replace with your actual WebAPI URL
            await client.PostAsJsonAsync(apiUrl, error);
        }
    }



