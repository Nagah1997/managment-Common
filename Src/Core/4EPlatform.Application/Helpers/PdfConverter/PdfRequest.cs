using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Helpers.PdfConverter
{
    public class PdfRequest
    {
        [Required(ErrorMessage = "HTML content is required")]
        //[ScriptEditor]
        public string Html { get; set; }
        public bool?  IsWatermark { get; set; }
        public bool Skip { get; set; } = false;

        public CardType CardType { get; set; } = CardType.Studies;
    }
}
