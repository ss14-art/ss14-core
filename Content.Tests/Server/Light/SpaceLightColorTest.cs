using Content.Server.Light.EntitySystems;
using Content.Shared.CCVar;
using NUnit.Framework;
using Robust.Shared.Maths;

namespace Content.Tests.Server.Light;

[TestFixture]
public sealed class SpaceLightColorTest
{
    [TestCase("#8487db")]
    [TestCase("#808080")]
    public void AmbientColorStaysInSrgb(string hex)
    {
        Assert.That(SpaceLightSystem.ParseSpaceLightColor(hex), Is.EqualTo(Color.FromHex(hex)));
    }

    [Test]
    public void InvalidColorUsesSrgbDefault()
    {
        Assert.That(SpaceLightSystem.ParseSpaceLightColor("invalid"),
            Is.EqualTo(Color.FromHex(CCVars.DefaultSpaceLightColor)));
    }
}
