#if RUSTSPACE_LINDA_REUSE
using Content.Server.Atmos.EntitySystems;
using Content.Shared.Atmos;
using NUnit.Framework;

namespace Content.Tests.Server.Atmos;

[TestFixture, TestOf(typeof(AtmosphereSystem))]
public sealed class AtmosphereArchiveTest
{
    [Test]
    public void ReusedSnapshotMatchesFreshCopy()
    {
        var air = new GasMixture(2500f) { Temperature = 293.15f };
        air.SetMoles(Gas.Oxygen, 20f);
        var previous = new GasMixture();
        previous.SetMoles(Gas.Nitrogen, 8f);
        previous.ReactionResults[0] = 42f;

        var snapshot = AtmosphereSystem.ArchiveMixture(air, previous);

        Assert.That(snapshot, Is.SameAs(previous));
        Assert.That(snapshot.Equals(new GasMixture(air)), Is.True);
        Assert.That(snapshot.ReactionResults[0], Is.Zero);
        air.SetMoles(Gas.Oxygen, 1f);
        Assert.That(snapshot.GetMoles(Gas.Oxygen), Is.EqualTo(20f));
    }

    [Test]
    public void MissingImmutableOrLiveSnapshotIsReplaced()
    {
        var air = new GasMixture(2500f);
        air.SetMoles(Gas.Oxygen, 12f);
        foreach (var previous in new[] { null, air, GasMixture.SpaceGas })
        {
            var snapshot = AtmosphereSystem.ArchiveMixture(air, previous);
            Assert.That(snapshot, Is.Not.SameAs(previous));
            Assert.That(snapshot.Equals(new GasMixture(air)), Is.True);
        }
    }

    [Test]
    public void SeparateObjectsSharingTheLiveArrayAreNotReused()
    {
        var moles = new float[Atmospherics.AdjustedNumberOfGases];
        var air = new GasMixture(moles, 300f);
        var previous = new GasMixture(moles, 200f);

        var snapshot = AtmosphereSystem.ArchiveMixture(air, previous);
        air.SetMoles(Gas.Oxygen, 5f);

        Assert.That(snapshot, Is.Not.SameAs(previous));
        Assert.That(snapshot.GetMoles(Gas.Oxygen), Is.Zero);
        Assert.That(previous.Temperature, Is.EqualTo(200f));
    }
}
#endif
