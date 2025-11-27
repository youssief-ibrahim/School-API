using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntityFrameworkCore.EncryptColumn.Attribute;
using Microsoft.AspNetCore.Identity;

namespace School.Core.Models
{
    public class ApplicationUser:IdentityUser
    {
        public string? address { get; set; }
        [EncryptColumn]
        public string Code { get; set; }
        public virtual List<RefreshToken>? RefreshTokens { get; set; }
    }

}
