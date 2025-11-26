using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class RegisterDTO
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public RegisterDTO() { }
        public RegisterDTO(string username, string email)
        {
            Username = username;
            Email = email;
        }
    }
}
