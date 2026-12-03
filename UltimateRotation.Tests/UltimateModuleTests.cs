using Xunit;

namespace UltimateRotation.Tests;

public class UltimateModuleTests
{
    [Fact]
    public void EveryUltimateJobHasItsOwnRotation()
    {
        foreach (var job in JobCatalog.All)
            Assert.True(UltimateModule.HasRotation(job.SpecName), job.EnglishName);
    }

    [Fact]
    public void NoBossPressesNothingAndDoesNotAskTheRotation()
    {
        var asked = false;
        var choice = UltimateModule.Choose("Paladin", hasBoss: false, animationLockMs: 0, gcdRemainMs: 0, casting: false, _ =>
        {
            asked = true;
            return true;
        });

        Assert.Null(choice);
        Assert.False(asked);
    }

    [Fact]
    public void ALockOrACastPressesNothing()
    {
        Assert.Null(UltimateModule.Choose("Warrior", true, animationLockMs: 200, gcdRemainMs: 0, casting: false, _ => true));
        Assert.Null(UltimateModule.Choose("Warrior", true, animationLockMs: 0, gcdRemainMs: 0, casting: true, _ => true));
    }

    [Fact]
    public void TheGcdQueueWindowPressesAWeaponskillNotAnAbility()
    {
        var choice = UltimateModule.Choose("WhiteMage", true, 0, gcdRemainMs: 200, casting: false, _ => true);
        Assert.NotNull(choice);
        Assert.True(choice.Value.Weaponskill);
        Assert.Equal("Afflatus Misery", choice.Value.Name);
    }

    [Fact]
    public void BetweenGcdsAnAbilityIsPressed()
    {
        var choice = UltimateModule.Choose("WhiteMage", true, 0, gcdRemainMs: 1_800, casting: false, _ => true);
        Assert.NotNull(choice);
        Assert.False(choice.Value.Weaponskill);
        Assert.Equal("Presence of Mind", choice.Value.Name);
    }

    [Fact]
    public void AWeaponskillThatIsNotReadyFallsThroughToTheCombo()
    {
        var choice = UltimateModule.Choose(
            "Paladin",
            true,
            0,
            gcdRemainMs: 0,
            casting: false,
            id => id == 9);

        Assert.Equal((uint)9, choice?.ActionId);
        Assert.Equal("Fast Blade", choice?.Name);
    }

    [Fact]
    public void AFinishedGcdPressesTheWeaponskillEvenWhenAnAbilityIsReady()
    {
        var choice = UltimateModule.Choose("WhiteMage", true, 0, gcdRemainMs: 0, casting: false, _ => true);
        Assert.Equal("Afflatus Misery", choice?.Name);
        Assert.True(choice?.Weaponskill);
    }

    [Fact]
    public void AReadySpenderComesBeforeTheComboStarter()
    {
        var choice = UltimateModule.Choose("Paladin", true, 0, gcdRemainMs: 100, casting: false, _ => true);
        Assert.Equal("Blade of Valor", choice?.Name);
    }

    [Fact]
    public void AnUnknownJobPressesNothing()
    {
        Assert.Null(UltimateModule.Choose("BlueMage", true, 0, 0, false, _ => true));
        Assert.Null(UltimateModule.Choose(null, true, 0, 0, false, _ => true));
    }
}
