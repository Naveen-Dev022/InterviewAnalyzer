using FluentAssertions;
using InterviewAnalyzer.Application.DTO;
using InterviewAnalyzer.Domain.Entities;
using InterviewAnalyzer.Infrastructure.Data;
using InterviewAnalyzer.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewAnalyzer.Infrastructure.Tests.Repositories
{
    public class UserRepositoryTests
    {
        private InterviewAnalyzerDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<InterviewAnalyzerDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new InterviewAnalyzerDbContext(options);
        }

        [Fact]
        public async Task AddAsync_Should_Save_User()
        {
            // Arrange
            using var context = CreateContext();
            var repository = new UserRepository(context);
            var user = new User("test@test.com");

            // Act
            await repository.AddAsync(user);

            // Assert
            var savedUser =
                await context.Users.FirstOrDefaultAsync();

            savedUser.Should().NotBeNull();
            savedUser!.Email.Should().Be("test@test.com");
        }
    }
}
