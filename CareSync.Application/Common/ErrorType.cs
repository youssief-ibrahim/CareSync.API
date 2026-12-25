using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareSync.Application.Common
{
    public enum ErrorType
    {
        None = 0,
        Validation,
        NotFound,
        Conflict,
        Unauthorized,
        Forbidden
    }
}
