using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAutomationRequestMgt.Core.DTOs
{
    public class PendingRequestDto
    {
        public string Type { get; set; } // "Application" or "Change"
        public string Title { get; set; }
        public string Status { get; set; }
        public string RequestedBy { get; set; }
        public DateTime DateCreated { get; set; }
        public long RequestId { get; set; }
    }
}
