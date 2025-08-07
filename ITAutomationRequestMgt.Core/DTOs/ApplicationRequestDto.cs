using ITAutomationRequestMgt.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAutomationRequestMgt.Core.DTOs
{
    public class ApplicationRequestDto : BaseModel<long>
    {
        public string Department { get; set; }
        public string PendingWith { get; set; }
        public string PendingWithPosition { get; set; }
        public DateTime HodApprovalDate { get; set; }
        public string RequestType { get; set; }
        public string ApplicationType { get; set; }
        public string Requester { get; set; }
        public long FunctionId { get; set; }
        public long LocationId { get; set; }
        public string FunctionName { get; set; }
        public string LocationName { get; set; }
        public string ApplicationName { get; set; }
        public string ControlNumber { get; set; }
        public string HODToApprove { get; set; }
        public DateTime RequestDate { get; set; }
        public string Owner { get; set; }
        public string TechnicalOwner { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Explanation { get; set; }
        public string Justification { get; set; }
        public string BusinessImpact { get; set; }
        public string Status { get; set; }
        public string HODApprovalStatus { get; set; }
        public string HODApprovalComment { get; set; }
        public string Type { get; set; }
        public string SignOffStage { get; set; } // E.g., "Requester", "HOD", "IS Security"
        public string SignOffStatus { get; set; }
        public string SignOffComment { get; set; }
        public string TechnicalAssignmentComment { get; set; }
    
        public string SignOffRequesterComment { get; set; }
        public string SignOffHODComment { get; set; }
        public string SignOffISSecurity_ITInternalControlComment { get; set; }
        public string ISSecurity_ITInternalControlToApprove { get; set; }
        public List<ApplicationRequestDocumentDto> Documents { get; set; }
        public string Priority { get; set; }

    }
}
