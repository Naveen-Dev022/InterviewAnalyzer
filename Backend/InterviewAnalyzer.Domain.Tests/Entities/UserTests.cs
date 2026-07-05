using FluentAssertions;
using InterviewAnalyzer.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewAnalyzer.Domain.Tests.Entities
{
    public class UserTests
    {
        [Fact]
        public void ChangeEmail_WhenUserIsNotVerified_ShouldUpdateEmail()
        {
            //Arrange
            string oldEmail = "old@test.com";
            string newEmail = "new@test.com";
            User user = new User(oldEmail);

            //Act
            user.ChangeEmail(newEmail);

            //Assert
            user.Email.Should().Be(newEmail);

        }

        [Fact]
        public void ChangeEmail_WhenUserIsVerified_ShouldThrowException()
        {
            // Arrange
            string oldEmail = "old@test.com";
            string newEmail = "new@test.com";
            var user = new User(oldEmail);

            user.VerifyEmail();

            // Act
            Action act = () => user.ChangeEmail(newEmail);

            // Assert
            act.Should()
               .Throw<InvalidOperationException>()
               .WithMessage("Verified user email cannot be changed");
        }
    }
}
