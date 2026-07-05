using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewAnalyzer.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }
        public string Email { get; private set; }
        public bool IsVerified { get; private set; }

        //Ctor
        public User(string email)
        {
            Id = Guid.NewGuid();
            Email = email;
        }

        public void VerifyEmail()
        {
            IsVerified = true;
        }
        public void ChangeEmail(string newEmail)
        {
            if (IsVerified)
            {
                throw new InvalidOperationException(
                    "Verified user email cannot be changed");
            }

            Email = newEmail;
        }
    }
}
