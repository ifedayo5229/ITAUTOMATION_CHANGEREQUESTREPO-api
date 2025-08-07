using ITAutomationRequestMgt.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAutomationRequestMgt.Core.DTOs
{
    public class ApplicationRequestDetailsDto : BaseModel<long>
    {
      
            public ApplicationRequestDto Request { get; set; }
            public List<ApplicationRequestCommentsDto> Comments { get; set; }
        

    }
}
