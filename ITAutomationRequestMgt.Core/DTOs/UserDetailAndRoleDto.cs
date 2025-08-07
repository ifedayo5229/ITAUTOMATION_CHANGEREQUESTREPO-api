using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAutomationRequestMgt.Core.DTOs
{
    public class UserDetailAndRoleDto
    {
        public string Id { get; set; }
        public string EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Position { get; set; }
        public string LocationName { get; set; }
        public string FunctionName { get; set; }
        public string RoleName { get; set; }
        public long RoleId { get; set; }
    }
}
