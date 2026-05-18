using System.Text;
using Newtonsoft.Json;

namespace WebAPI.Middlewares;

public class ResponseFormatMiddleware
{
    private readonly ILogger<ResponseFormatMiddleware> _logger;
    private readonly RequestDelegate _next;

    public ResponseFormatMiddleware(RequestDelegate next, ILogger<ResponseFormatMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        var originalBodyStream = context.Response.Body;

        try
        {
            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            await _next(context);

            var responseContent = await GetResponseContent(responseBody);

            if (ShouldTransformResponseToXml(context) && !string.IsNullOrEmpty(responseContent))
            {
                var xmlResponse = ConvertJsonToXml(responseContent);

                if (xmlResponse != null)
                {
                    context.Response.ContentType = "application/xml";

                    var xmlBytes = Encoding.UTF8.GetBytes(xmlResponse);
                    context.Response.ContentLength = xmlBytes.Length;

                    await originalBodyStream.WriteAsync(xmlBytes, 0, xmlBytes.Length);
                    return; // Exit early after XML transformation
                }
            }

            // Write the other
            var bytes = Encoding.UTF8.GetBytes(responseContent);
            await originalBodyStream.WriteAsync(bytes, 0, bytes.Length);
        }
        finally
        {
            context.Response.Body = originalBodyStream;
        }
    }

    private static bool ShouldTransformResponseToXml(HttpContext context)
    {
        var acceptHeader = context.Request.Headers.Accept.ToString();
        if (!string.IsNullOrEmpty(acceptHeader))
            return acceptHeader.Contains("application/xml") ||
                   acceptHeader.Contains("text/xml");

        return false;
    }

    private static async Task<string> GetResponseContent(MemoryStream responseBody)
    {
        responseBody.Seek(0, SeekOrigin.Begin);
        using var reader = new StreamReader(responseBody);
        return await reader.ReadToEndAsync();
    }

    private static string? ConvertJsonToXml(string jsonResponse)
    {
        try
        {
            var jsonObject = JsonConvert.DeserializeObject(jsonResponse);
            
            if (jsonObject == null)
                return null;

            if (jsonObject is Newtonsoft.Json.Linq.JObject)
            {
                var doc = JsonConvert.DeserializeXmlNode(jsonResponse, "response");
                return doc?.OuterXml;
            }
            
            // If it's an array or other structure, wrap it in an object
            var wrappedJson = $"{{\"data\": {jsonResponse}}}";
            var wrappedDoc = JsonConvert.DeserializeXmlNode(wrappedJson, "response");
            return wrappedDoc?.OuterXml;
        }
        catch (Exception)
        {
            // If JSON parsing fails, wrap the content in a simple XML structure
            return $"<?xml version=\"1.0\" encoding=\"UTF-8\"?><response><content>{System.Security.SecurityElement.Escape(jsonResponse)}</content></response>";
        }
    }
}