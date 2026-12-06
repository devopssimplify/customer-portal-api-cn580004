using Xunit;

public class ServiceInfoTests
{
    [Fact]
    public void NameIsSet() => Assert.Equal("customer-portal-api-cn580004", ServiceInfo.Name);
}
