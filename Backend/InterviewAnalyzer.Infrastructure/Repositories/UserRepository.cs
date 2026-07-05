using InterviewAnalyzer.Application.Interfaces.Persistence;
using InterviewAnalyzer.Domain.Entities;
using InterviewAnalyzer.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewAnalyzer.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly InterviewAnalyzerDbContext _context;
        public UserRepository(InterviewAnalyzerDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetByEmailAsync(string email)
        {

            var user = await _context.Users
              .FirstOrDefaultAsync(u => u.Email == email);
            return user;

        }
        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }
    }
}
