using ITAutomationRequestMgt.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace ITAutomationRequestMgt.Core.DTOs
{
    public class ApplicationRequestDocumentDto : BaseModel<long>
    {
        public long ApplicationRequestId{ get; set; }  
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public byte[] FileBytes { get; set; }
        public string UploadedBy { get; set; }

    }
}
