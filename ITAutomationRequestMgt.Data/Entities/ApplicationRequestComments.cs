using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAutomationRequestMgt.Data.Entities
{
    public class ApplicationRequestComments : Entity<long>
    {
        public long ApplicationRequestId { get; set; }
        public string Comment { get; set; }
    }
}
