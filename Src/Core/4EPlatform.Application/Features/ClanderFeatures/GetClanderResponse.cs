using _4EPlatForm.Infrastrucure.StoredTables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.ClanderFeatures
{
    public class GetClanderResponse
    {
        public List<ClanderItemsByDateDto> Items { get; set; } = [];
    }
    public class ClanderItemsByDateDto
    {
        public DateTime Date { get; set; }

        public int Count { get; set; }

        public List<ClanderItemDto> Items { get; set; } = [];
    }
   
}
