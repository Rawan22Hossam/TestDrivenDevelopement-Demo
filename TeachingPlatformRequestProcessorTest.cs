using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Shouldly;

namespace TestDrivenDevelopement.Core.Tests
{
    public class TeachingPlatformRequestProcessorTest
    {
        [Fact]
        public void Should_Return_Login_Response_With_Success()
        {
            //Arrange 
            var request = new LoginRequest
            {
                UserName = "test@request.com",
                Password = "R22#aertyu"
            };
            var processor = new TeachingPlatformRequestProcessor();

            //Act
            LoginResponse result = processor.Login(request);

            //Assert
            Assert.NotNull(result);
            result.ShouldNotBeNull();
        }
    }
}
