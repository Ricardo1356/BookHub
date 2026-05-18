using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{

    public class RequestLog : BaseEntity
    {
        [Required]
        [MaxLength(10)]
        public required string Method { get; set; } = string.Empty;
        [Required]
        [MaxLength(500)]
        public required string Path { get; set; } = string.Empty;
        [MaxLength(10)]
        public string? Source { get; set; }
        public string? RemoteIpAddress { get; set; }
        public int StatusCode { get; set; }
        public long DurationMs { get; set; }
        [MaxLength(1000)]
        public string? UserAgent { get; set; }
        [MaxLength(2000)]
        public string? QueryString { get; set; }
        [MaxLength(100)]
        public string? ContentType { get; set; }
        [MaxLength(100)]
        public string? ResponseContentType { get; set; }
        public long? RequestBodySize { get; set; }
        public long? ResponseBodySize { get; set; }
    }
}