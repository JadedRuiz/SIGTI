using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace AuthComponent.Core.Clases.Helpers
{
    public static class MimeHelper
    {
        public static string GetMimeType(string input)
        {
            var ext = Path.GetExtension(input)?.ToLowerInvariant();

            return ext switch
            {
                ".pdf" => "application/pdf",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".mp4" => "video/mp4",
                _ => "application/octet-stream"
            };
        }
    }
}
