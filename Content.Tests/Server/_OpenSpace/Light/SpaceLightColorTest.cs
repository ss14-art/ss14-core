using Content.Server.Light.EntitySystems;
using Content.Shared.CCVar;
using NUnit.Framework;
using Robust.Shared.GameObjects;
using Robust.Shared.Maths;

namespace Content.Tests.Server._OpenSpace.Light;

[TestFixture]
public sealed class SpaceLightColorTest
{
    [TestCase("#8487db")]
    [TestCase("#808080")]
    public void AmbientColorMatchesPinnedEngine(string hex)
    {
        Assert.That(SpaceLightSystem.ParseSpaceLightColor(hex), Is.EqualTo(Expected(Color.FromHex(hex))));
    }

    [Test]
    public void InvalidColorUsesEngineDefault()
    {
        Assert.That(SpaceLightSystem.ParseSpaceLightColor("invalid"),
            Is.EqualTo(Expected(Color.FromHex(CCVars.DefaultSpaceLightColor))));
    }

    private static Color Expected(Color srgb)
    {
        // Read the engine assembly's actual version independently of the build symbol.
        // A stale or incorrect MSBuild choice will therefore fail this test.
        var engineVersion = typeof(SharedMapSystem).Assembly.GetName().Version!;
        return engineVersion.Major >= 300 ? srgb : Color.FromSrgb(srgb);
    }
}
