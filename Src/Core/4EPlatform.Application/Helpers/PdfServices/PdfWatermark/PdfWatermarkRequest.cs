using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace _4EPlatform.Application.Helpers.PdfServices.PdfWatermark
{
    public class PdfWatermarkRequest
    {
        public IFormFile? File { get; set; }
        public string? Path { get; set; }  
        
    }
}
