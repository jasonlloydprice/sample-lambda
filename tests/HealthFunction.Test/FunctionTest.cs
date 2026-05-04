using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.TestUtilities;
using Xunit;

namespace HealthFunction.Tests
{
    public class FunctionTest
    {
        [Fact]
        public void TestHealthEndpointReturns200WithOkBody()
        {
            var context = new TestLambdaContext();
            var request = new APIGatewayProxyRequest();

            var function = new Function();
            var response = function.FunctionHandler(request, context);

            Assert.Equal(200, response.StatusCode);
            Assert.Equal("{\"status\": \"ok\"}", response.Body);
            Assert.Equal("application/json", response.Headers["Content-Type"]);
        }
    }
}
