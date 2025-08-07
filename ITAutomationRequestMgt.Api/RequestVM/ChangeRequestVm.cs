namespace ITAutomationRequestMgt.Api.RequestVM
{
    public class ChangeRequestVm
    {
        public string Requester { get; set; }
        public long FunctionId { get; set; }
        public long LocationId { get; set; }
        public string FunctionName { get; set; }
        public string LocationName { get; set; }
        public long ApplicationId { get; set; }
        public string ApplicationName { get; set; } 
        public string Owner { get; set; }
        public string Explanation { get; set; }
        public string Justification { get; set; }
        public string BusinessImpact { get; set; }
        public bool IsAdd { get; set; }
        public bool IsDelete { get; set; }
        public bool IsModify { get; set; }
    }
}
