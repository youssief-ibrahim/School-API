using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace School.Core.Models
{
    [Owned] // owned entity type in EF Core
    public class RefreshToken
    {
        public string Token { get; set; }
        public DateTime ExpireOn { get; set; }
        public bool IsExpired => DateTime.UtcNow >= ExpireOn; // time now greatwr than expireon
        public DateTime CreatedOn { get; set; }
        public DateTime? RevokedOn { get; set; } // user is exit تسجيل خروج او كريت توكن جديد
        public bool IsActive => RevokedOn == null && !IsExpired;
    }
}
