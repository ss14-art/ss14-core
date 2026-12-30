// SPDX-FileCopyrightText: 2025 Aiden <28298836+Aidenkrz@users.noreply.github.com>
// SPDX-FileCopyrightText: 2025 PJB3005 <pieterjan.briers+git@gmail.com>
//
// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Shared.Atmos;
using NUnit.Framework;

namespace Content.Tests.Shared.Atmos;

[TestFixture, TestOf(typeof(GasMixture))]
[Parallelizable(ParallelScope.All)]
public sealed class GasMixtureTest
{
    // Open-Space-Start
    [Test]
    public void ClonePreservesValuesAndOwnsItsBuffers()
    {
        var source = new GasMixture(2500f) { Temperature = 293.15f };
        source.SetMoles(Gas.Oxygen, 20f);
        source.ReactionResults[0] = 42f;

        var clone = source.Clone();
        Assert.That(clone, Is.Not.SameAs(source));
        Assert.That(clone.Volume, Is.EqualTo(source.Volume));
        Assert.That(clone.Temperature, Is.EqualTo(source.Temperature));
        Assert.That(clone.GetMoles(Gas.Oxygen), Is.EqualTo(20f));
        Assert.That(clone.ReactionResults[0], Is.Zero);

        clone.SetMoles(Gas.Oxygen, 1f);
        clone.ReactionResults[0] = 1f;
        Assert.That(source.GetMoles(Gas.Oxygen), Is.EqualTo(20f));
        Assert.That(source.ReactionResults[0], Is.EqualTo(42f));
    }

    [Test]
    public void CloneOfImmutableGasReturnsOriginal()
    {
        var source = GasMixture.SpaceGas;
        Assert.That(source.Clone(), Is.SameAs(source));
    }
    // Open-Space-End

    [Test]
    public void TestEnumerate()
    {
        var mixture = new GasMixture();
        mixture.SetMoles(Gas.Oxygen, 20);
        mixture.SetMoles(Gas.Nitrogen, 10);
        mixture.SetMoles(Gas.Plasma, 80);

        var expectedList = new (Gas, float)[Atmospherics.TotalNumberOfGases];
        for (var i = 0; i < Atmospherics.TotalNumberOfGases; i++)
        {
            expectedList[i].Item1 = (Gas)i;
        }

        expectedList[(int)Gas.Oxygen].Item2 = 20f;
        expectedList[(int)Gas.Nitrogen].Item2 = 10f;
        expectedList[(int)Gas.Plasma].Item2 = 80f;

        Assert.That(mixture, Is.EquivalentTo(expectedList));
    }
}
