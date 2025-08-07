using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAutomationRequestMgt.Data.Entities
{
    public class ChangeRequest : Entity<long>
    {
        public string Requester { get; set; }
        public string Department { get; set; }
        public string ApplicationName { get; set; }    
        public string ControlNumber { get; set; }
        public string HODToApprove { get; set; }
        public DateTime RequestDate { get; set; }

        public string SystemImpacted { get; set; }

        public bool IsAdd { get; set; }
        public bool IsModify { get; set; }
        public bool IsDelete { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public string ChangeExplanation { get; set; }
        public string Justification { get; set; }

        public string BusinessImpact { get; set; }

        public string RollbackPlan { get; set; }
        public string PendingWith { get; set; }
        public string HODApprovalStatus { get; set; }
        public string HODApprovalComment { get; set; }
        public string PendingWithPosition { get; set; }
        public DateTime HodApprovalDate { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public string TechnicalOwner { get; set; }
        public string TechnicalAssignmentComment { get; set; }

    }
}
