using System.Reflection;

namespace Tests;

[TestFixture]
public class AssemblyLoads
{
    [Test]
    public void Test()
    {
        Assembly assembly = Assembly.Load("HartUI");
        Assert.That(assembly.GetExportedTypes(), Is.Not.Empty);
    }
}