using ITAutomationRequestMgt.Core.Dtos;
using ITAutomationRequestMgt.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAutomationRequestMgt.Core.Interfaces.Services
{
    public interface IJWTService
    {
        string GenerateToken(AppUserDto users);
    }
}
