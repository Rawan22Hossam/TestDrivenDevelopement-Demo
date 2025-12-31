using System;

namespace TestDrivenDevelopement.Core.Tests
{
    internal class TeachingPlatformRequestProcessor
    {
        public TeachingPlatformRequestProcessor()
        {
        }

        internal LoginResponse Login(LoginRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException();
            }
            return new LoginResponse
            {
                Message = "Login Success"
            };
        }
    }
}