using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewAnalyzer.Application.DTO
{
    public class RegisterUserRequest
    {
        public string Email { get; set; } = string.Empty;
    }
}
