using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.Core.DTO.Role
{
    public class UserRoleClams
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public List<Rolepropertie> Roleproperties { get; set; }
    }
}
