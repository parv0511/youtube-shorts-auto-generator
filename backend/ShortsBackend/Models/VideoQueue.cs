using System;
using System.ComponentModel.DataAnnotations;

namespace ShortsBackend.Models
{
    public class VideoQueue
    {
        [Key] // Primary key
        public int Id { get; set; }

        public string DeviceName { get; set; } = string.Empty; // Device name (e.g., iPhone 15)
        public string Specs { get; set; } = string.Empty;      // JSON string for specifications
        public string ImageUrl { get; set; } = string.Empty;   // URL of the device image
        public string VideoPath { get; set; } = string.Empty;  // Path to the generated video
        public string Status { get; set; } = "queued";         // queued / processing / completed
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
