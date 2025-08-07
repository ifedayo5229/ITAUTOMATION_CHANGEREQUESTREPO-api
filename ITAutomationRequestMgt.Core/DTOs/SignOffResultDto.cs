using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAutomationRequestMgt.Core.DTOs
{
    public class SignOffResultDto
    {
        public long Id { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public string CurrentStage { get; set; }
        public string PendingWith { get; set; }
    }
}
