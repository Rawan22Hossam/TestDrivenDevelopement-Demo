using System.Security.Cryptography.X509Certificates;

namespace TestDrivenDevelopement.Core.Tests
{
    public class LoginRequest
    {
        public LoginRequest()
        {

        }
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}