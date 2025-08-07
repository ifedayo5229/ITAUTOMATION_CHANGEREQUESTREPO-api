using ITAutomationRequestMgt.Core.Dtos;
using ITAutomationRequestMgt.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAutomationRequestMgt.Core.Interfaces.Repositories
{
    public interface IPermissionRepository
    {
        Task<PermissionDto[]> GetPermissions();
        Task<PermissionDto> GetById(long permissionId);
        Task<RolePermissionDto[]> GetSuperuserPermissions();

    }
}
