using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAutomationRequestMgt.Core.DTOs
{
    public class HodApprovalResultDto
    {
        public long Id { get; set; }
        public string Type { get; set; }
        public string Title { get; set; }
        public string Status { get; set; }
        public string HODApprovalStatus { get; set; }
        public string HODApprovalComment { get; set; }
        public DateTime? HodApprovalDate { get; set; }
        public string PendingWithPosition { get; set; }
    }
}
