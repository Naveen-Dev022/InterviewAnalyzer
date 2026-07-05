using InterviewAnalyzer.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewAnalyzer.Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<UserResponse> RegisterUser(RegisterUserRequest request);
        Task<List<UserResponse>> GetAllUsers();
    }
}
