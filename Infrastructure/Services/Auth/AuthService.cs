using Core.DTOs.AuthDTOs;
using Core.Interfaces;
using Core.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> userManager;
        private readonly SignInManager<AppUser> signInManager;
        public Task<AuthResponseDTO> LoginAsync(LoginDTO login)
        {
            throw new NotImplementedException();
        }

        public Task<AuthResponseDTO> RegisterUserAsync(RegisterUserDTO newUser)
        {
            throw new NotImplementedException();
        }
    }
}
