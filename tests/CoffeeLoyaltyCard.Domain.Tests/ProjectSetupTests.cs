using System.Reflection;
using System.Runtime.Versioning;

namespace CoffeeLoyaltyCard.Domain.Tests;

public class ProjectSetupTests
{
    [Fact]
    public void DomainAssemblyLoadsWithNet10Target()
    {
        var domainAssembly = Assembly.Load("CoffeeLoyaltyCard.Domain");
        var targetFramework = domainAssembly.GetCustomAttribute<TargetFrameworkAttribute>();

        Assert.Equal(".NETCoreApp,Version=v10.0", targetFramework?.FrameworkName);
    }
}
