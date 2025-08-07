using ITAutomationRequestMgt.Core.DTOs;
using ITAutomationRequestMgt.Core.Exceptions;
using ITAutomationRequestMgt.Core.Interfaces.Managers;
using ITAutomationRequestMgt.Core.Interfaces.Repositories;
using ITAutomationRequestMgt.Core.Interfaces.Services;
using ITAutomationRequestMgt.Core.Models;
using ITAutomationRequestMgt.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ITAutomationRequestMgt.Core.DTOs;
using ITAutomationRequestMgt.Core.Models;

namespace ITAutomationRequestMgt.Core.Interfaces.Managers
{
    public interface IUserManager
    {
        Task<AppUserDto> CreateUser(AppUserDto model);
        Task<Page<AppUserDto>> GetUsers(int pageNumber, int pageSize);
        Task<AppUserDto> Deactivate(string userId);
        Task<AppUserDto> Activate(string userId);
        Task<AppUserDto> Update(AppUserDto model);
        Task<AppUserDto[]> GetAllUsers();
        // Task<AppUserDto[]> GetManagers();
        Task<AppUserDto[]> GetHRBPs();
        Task<AppUserDto[]> FunctionalDirectors();
        Task<UserRoleDto> AssignRoletoUser(string userId, long roleId);
        // Task<int> RemoveUserRole(long Id);
        Task<int> AssignMultipleRolestoUser(string userId, long[] roleId);
        Task<int> RemoveUserRole(string userId, long Id);

        //    Task<AppUserDto[]> GetSharedServicesUsers();
        //    Task<bool> CreateDelegation(DateTime startdate, DateTime enddate, string DOA);
        Task<AppUserDto[]> GetUnitHeads();

        Task<List<AppUserDto>> GetUsersByRole(string roleName);

    }
}
