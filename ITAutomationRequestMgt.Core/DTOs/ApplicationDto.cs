using ITAutomationRequestMgt.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAutomationRequestMgt.Core.DTOs
{
    public class ApplicationDto :BaseModel<long>
    {
        public long RequestId { get; set; }
        public string ApplicationName { get; set; }
        public string ApplicationOwner { get; set; }
        public string TechnicalOwner { get; set; }
        public string Department { get; set; }
        public string ControlNumber { get; set; }
        public DateTime DateWentLive { get; set; }
        public string Explanation { get; set; }
        public string BusinessImpact { get; set; }
        public string Status { get; set; }
    }
}
