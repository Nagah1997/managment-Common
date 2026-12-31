using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.EvenFeatures.Command.GetAll
{
    public class GetAllEvenRequest
    {
        [PreventInjection]
        public string? Search { get; set; }
        public StudyType? StudyType { get; set; }
        public Guid? UserId { get; set; }
        public List<OrgTypeEven>? OrgType { get; set; } = new List<OrgTypeEven>();
        public HistoryAction? HistoryAction { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
    public enum OrgTypeEven
    {
        Study = 1,
        Document = 2,
        Task = 3,
        Sharing = 4,
        Request = 5,
        Setting = 6,
        Other = 7
    }
}
