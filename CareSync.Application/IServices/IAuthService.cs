using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CareSync.Application.Common.CareSync.Application.Common.CareSync.Application.Common;
using CareSync.Application.DTOs.Auth;

namespace CareSync.Application.IServices
{
    public interface IAuthService
    {
        Task<Result<AuthDto>> RegisterAsync(RegisterDto dto);
        Task<Result<AuthDto>> LoginAsync(LoginDto dto);
    }
}
