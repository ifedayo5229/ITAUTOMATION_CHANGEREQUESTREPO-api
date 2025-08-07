using ITAutomationRequestMgt.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace ITAutomationRequestMgt.Core.DTOs
{
    public class ChangeRequestDto : BaseModel<long>
    {
        public long FunctionId { get; set; }
        public long LocationId { get; set; }
        public string FunctionName { get; set; }
        public string LocationName { get; set; }
        public long ApplicationId { get; set; }
        public string ApplicationName { get; set; }
        public string Requester { get; set; }
        public string Department { get; set; }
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
        public string Status { get; set; }
        public string PendingWithPosition { get; set; }
        public DateTime HodApprovalDate { get; set; }
        public string SignOffStage { get; set; } // E.g., "Requester", "HOD", "IS Security"
        public string SignOffStatus { get; set; }
        public string SignOffComment { get; set; }
        public string Type { get; set; }
        public string TechnicalAssignmentComment { get; set; }
        public string SignOffRequesterComment { get; set; }
        public string SignOffHODComment { get; set; }
        public string SignOffISSecurity_ITInternalControlComment { get; set; }
        public string ISSecurity_ITInternalControlToApprove { get; set; }
    }
}
