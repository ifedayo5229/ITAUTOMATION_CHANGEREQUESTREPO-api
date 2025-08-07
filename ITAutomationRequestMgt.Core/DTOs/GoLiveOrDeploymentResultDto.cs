using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAutomationRequestMgt.Core.DTOs
{
    public class GoLiveOrDeploymentResultDto
    {
        public long RequestId { get; set; }
        public string RequestType { get; set; } // "Application" or "Change"
        public string ApplicationName { get; set; }
        public string FinalStatus { get; set; } // "Live" or "Deployed"
        public DateTime ActionDate { get; set; }
        public string PerformedBy { get; set; }
    }
}
