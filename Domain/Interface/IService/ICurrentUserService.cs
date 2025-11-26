using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interface.IService
{
    public interface ICurrentUserService
    {
        string? UserId { get; }
    }
}
