using Core.DTOs.AuthDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDTO> RegisterUserAsync(RegisterUserDTO newUser);
        Task<AuthResponseDTO> LoginAsync(LoginDTO login);
    }
}
