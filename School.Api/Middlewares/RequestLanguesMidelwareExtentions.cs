namespace School.Api.Middlewares
{
    public static class RequestLanguesMidelwareExtentions
    {
        public static IApplicationBuilder UseRequestLanguesMidelware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RequestLanguesMidelware>();
        }
    }
}
