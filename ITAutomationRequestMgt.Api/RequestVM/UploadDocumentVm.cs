using Microsoft.AspNetCore.Http;

namespace ITAutomationRequestMgt.Api.RequestVM
{
    public class UploadDocumentVm
    {
       
            public string ApplicationRequestId { get; set; }
            public IFormFile[] UploadFiles { get; set; }
        
    }
}
