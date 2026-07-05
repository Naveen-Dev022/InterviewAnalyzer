using FluentAssertions;
using FluentValidation;
using InterviewAnalyzer.Application.DTO;
using InterviewAnalyzer.Application.Interfaces.Persistence;
using InterviewAnalyzer.Application.Services;
using InterviewAnalyzer.Application.Validators;
using InterviewAnalyzer.Domain.Entities;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace InterviewAnalyzer.Application.Tests.Services
{
    public class UserServiceTest
    {
        [Fact]
        public async Task RegisterUser_WhenEmailIsNew_ShouldCreateUser()
        {
            // Arrange
            var repositoryMock = new Mock<IUserRepository>();
            var validatorMock = new Mock<IValidator<RegisterUserRequest>>();

            repositoryMock
                .Setup(x => x.GetByEmailAsync("test@test.com"))
                .ReturnsAsync((User?)null);

            var service = new UserService(repositoryMock.Object,validatorMock.Object);

            var user = new RegisterUserRequest{Email = "test@test.com"};

            // Act
            await service.RegisterUser(user);

            // Assert
            repositoryMock.Verify(
                x => x.AddAsync(It.IsAny<User>()),
                Times.Once);
        }

        [Fact]
        public async Task RegisterUser_WhenEmailExists_ShouldThrowException()
        {
            // Arrange
            var repositoryMock = new Mock<IUserRepository>();
            var validatorMock = new Mock<IValidator<RegisterUserRequest>>();
            repositoryMock.Setup(x => x.GetByEmailAsync("test@test.com")).ReturnsAsync(new User("test@test.com"));

            var service = new UserService(repositoryMock.Object,validatorMock.Object);

            //Act
            Func<Task> act = () => service.RegisterUser(new RegisterUserRequest{Email = "test@test.com"});

            // Assert
            await act.Should()
                .ThrowAsync<InvalidOperationException>()
                .WithMessage("User already exists");

            repositoryMock.Verify(
                x => x.AddAsync(It.IsAny<User>()),
                Times.Never);
        }
    }
}
