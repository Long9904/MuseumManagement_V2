using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Options
{
    public class JwtSettings
    {
        [Required, MinLength(32)]
        public string SecretKey { get; set; } = default!;
        [Required] public string Issuer { get; set; } = default!;
        [Required] public string Audience { get; set; } = default!;
        [Range(1, int.MaxValue)] public int ExpireMinutes { get; set; }
        public double RefreshExpireDays { get; set; }
    }
}
