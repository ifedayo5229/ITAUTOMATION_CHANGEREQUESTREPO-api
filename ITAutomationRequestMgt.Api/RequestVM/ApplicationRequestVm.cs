using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace ITAutomationRequestMgt.Api.RequestVM
{
    public class ApplicationRequestVm
    {
        public long FunctionId { get; set; }
        public string ApplicationType { get; set; }
        public string ApplicationName { get; set; }
        public long LocationId { get; set; }
        public string Owner { get; set; }
        public string Explanation { get; set; }
        public string Justification { get; set; }
        public string BusinessImpact { get; set; }
       // public List<IFormFile> UploadFiles { get; set; }
        public IFormFile[] UploadFiles { get; set; }

    }
}
