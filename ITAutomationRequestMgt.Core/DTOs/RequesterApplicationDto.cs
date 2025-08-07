using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAutomationRequestMgt.Core.DTOs
{
    public class RequesterApplicationDto
    {
        public string Type { get; set; } 
        public string Explanation { get; set; }
        public string Status { get; set; }
        public string Requester { get; set; }
        public DateTime RequestDate { get; set; }
        public long Id { get; set; }
        public string Justification { get; set; }
        public string ApplicationName { get; set; }
        public string FunctionName { get; set; }
        public string LocationName { get; set; }
        public string ApplicationType { get; set; }
    }
}
