using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRSystem.WebAPI.Models
{
    [Table("errorlogs")]
    public class ErrorLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Column("message")]
        [Required(ErrorMessage = "Error message is required.")]
        [MaxLength(1000, ErrorMessage = "Message cannot exceed 1000 characters.")]
        public string Message { get; set; } = string.Empty;

        [Column("stacktrace")]
        [MaxLength(4000, ErrorMessage = "StackTrace cannot exceed 4000 characters.")]
        public string? StackTrace { get; set; }

        [Column("path")]
        [MaxLength(500, ErrorMessage = "Path cannot exceed 500 characters.")]
        public string? Path { get; set; }

        [Column("timestamp")]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
