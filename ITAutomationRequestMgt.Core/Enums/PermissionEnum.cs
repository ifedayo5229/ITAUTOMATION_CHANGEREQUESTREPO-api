using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAutomationRequestMgt.Core.Enums
{
    public enum PermissionEnum
    {

        Role,
        User,
        Locations,
        IVMSDevices,
        IVMSMaintenance,
        SafetyTraining,
        Reports,
        
    }

    public enum PermissionAction
    {
        Add, Update, Delete, Read
    }
}
