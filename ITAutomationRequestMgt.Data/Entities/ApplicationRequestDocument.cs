using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAutomationRequestMgt.Data.Entities
{
    public class ApplicationRequestDocument : Entity<long>
    {
        public long ApplicationRequestId { get; set; }  
        public string FilePath { get; set; }
        public string FileName { get; set; }

    }
}
