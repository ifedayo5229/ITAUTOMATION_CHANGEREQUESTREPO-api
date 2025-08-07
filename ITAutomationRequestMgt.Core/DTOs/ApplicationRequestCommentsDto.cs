using ITAutomationRequestMgt.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAutomationRequestMgt.Core.DTOs
{
    public class ApplicationRequestCommentsDto : BaseModel<long>
    {
        public long ApplicationRequestId { get; set; }
        public string Comment { get; set; }
    }
}
