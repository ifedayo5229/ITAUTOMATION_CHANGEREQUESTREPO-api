using ITAutomationRequestMgt.Core.Dtos;
using ITAutomationRequestMgt.Core.DTOs;
using ITAutomationRequestMgt.Core.Interfaces.Managers;
using ITAutomationRequestMgt.Core.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAutomationRequestMgt.Core.Managers
{
    public class PermissionManager : IPermissionManager
    {
        private readonly IPermissionRepository permissionRepository;
        public PermissionManager(IPermissionRepository permissionRepository)
        {
            this.permissionRepository = permissionRepository;
        }

        public async Task<PermissionDto[]> GetPermissions()
        {
            return await permissionRepository.GetPermissions();
        }
    }
}
