using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PCL.Core.Utils;

namespace PCL.Core.Test;

[TestClass]
public class FsReleaseUpdatePolicyTest
{
    [TestMethod]
    public void BetaChannel_ReceivesNewerBeta_AndHigherBaseStable()
    {
        FsReleaseVersion current = FsReleaseVersion.Parse("1.1.0-Beta");

        string[] eligible =
        [
            "1.1.0-Beta-hotfix",
            "1.1.0-Beta-emergency",
            "1.1.0-SP1-Beta",
            "1.1.1-Beta",
            "1.2.0-Beta",
            "1.1.1",
            "1.2.0",
            "1.2.0-emergency",
        ];
        foreach (string text in eligible)
        {
            Assert.IsTrue(FsReleaseUpdatePolicy.IsEligibleUpdate(
                    FsReleaseVersion.Parse(text), current, FsReleaseChannel.Beta),
                $"Beta 渠道应接收 {text}");
        }

        string[] ineligible =
        [
            "1.1.0-Beta",
            "1.1.0",
            "1.1.0-SP1",
            "1.1.0-hotfix",
            "1.1.0-emergency",
            "1.1.0-SP1-hotfix",
            "1.0.9",
        ];
        foreach (string text in ineligible)
        {
            Assert.IsFalse(FsReleaseUpdatePolicy.IsEligibleUpdate(
                    FsReleaseVersion.Parse(text), current, FsReleaseChannel.Beta),
                $"Beta 渠道不应接收 {text}");
        }
    }

    [TestMethod]
    public void StableChannel_ReceivesOnlyNewerNonBeta()
    {
        FsReleaseVersion current = FsReleaseVersion.Parse("1.1.0");

        string[] eligible =
        [
            "1.1.0-hotfix",
            "1.1.0-emergency",
            "1.1.0-SP1",
            "1.1.0-SP1-hotfix",
            "1.1.1",
            "1.2.0",
            "1.2.0-hotfix",
        ];
        foreach (string text in eligible)
        {
            Assert.IsTrue(FsReleaseUpdatePolicy.IsEligibleUpdate(
                    FsReleaseVersion.Parse(text), current, FsReleaseChannel.Stable),
                $"正式渠道应接收 {text}");
        }

        string[] ineligible =
        [
            "1.1.0",
            "1.1.0-Beta",
            "1.1.0-Beta-hotfix",
            "1.1.0-SP1-Beta",
            "1.2.0-Beta",
            "1.2.0-Beta-emergency",
            "1.0.9",
        ];
        foreach (string text in ineligible)
        {
            Assert.IsFalse(FsReleaseUpdatePolicy.IsEligibleUpdate(
                    FsReleaseVersion.Parse(text), current, FsReleaseChannel.Stable),
                $"正式渠道不应接收 {text}");
        }
    }

    [TestMethod]
    public void SelectLatestUpdate_PicksHighestEligibleVersion()
    {
        FsReleaseVersion currentBeta = FsReleaseVersion.Parse("1.1.0-Beta");
        var candidates = new List<FsReleaseVersion>
        {
            FsReleaseVersion.Parse("1.1.0"),
            FsReleaseVersion.Parse("1.1.0-Beta-hotfix"),
            FsReleaseVersion.Parse("1.1.1"),
            FsReleaseVersion.Parse("1.2.0-Beta"),
        };

        FsReleaseVersion? selectedBeta =
            FsReleaseUpdatePolicy.SelectLatestUpdate(candidates, currentBeta, FsReleaseChannel.Beta);
        Assert.IsNotNull(selectedBeta);
        Assert.AreEqual("1.2.0-Beta", selectedBeta!.ToString());

        FsReleaseVersion currentStable = FsReleaseVersion.Parse("1.1.0");
        FsReleaseVersion? selectedStable =
            FsReleaseUpdatePolicy.SelectLatestUpdate(candidates, currentStable, FsReleaseChannel.Stable);
        Assert.IsNotNull(selectedStable);
        Assert.AreEqual("1.1.1", selectedStable!.ToString());
    }

    [TestMethod]
    public void SelectLatestUpdate_ReturnsNull_WhenNoEligibleCandidate()
    {
        FsReleaseVersion currentBeta = FsReleaseVersion.Parse("1.1.0-Beta");
        var sameBaseStable = new List<FsReleaseVersion>
        {
            FsReleaseVersion.Parse("1.1.0"),
            FsReleaseVersion.Parse("1.1.0-SP1"),
            FsReleaseVersion.Parse("1.1.0-hotfix"),
        };
        Assert.IsNull(FsReleaseUpdatePolicy.SelectLatestUpdate(sameBaseStable, currentBeta, FsReleaseChannel.Beta));

        FsReleaseVersion currentStable = FsReleaseVersion.Parse("1.1.0");
        var betaOnly = new List<FsReleaseVersion>
        {
            FsReleaseVersion.Parse("1.1.0-Beta"),
            FsReleaseVersion.Parse("1.2.0-Beta"),
        };
        Assert.IsNull(FsReleaseUpdatePolicy.SelectLatestUpdate(betaOnly, currentStable, FsReleaseChannel.Stable));
    }

    [TestMethod]
    public void SelectLatestUpdate_SameBaseStable_IsOnlyOfferedToStableChannel()
    {
        FsReleaseVersion current = FsReleaseVersion.Parse("1.1.0-Beta");
        var candidate = new List<FsReleaseVersion> { FsReleaseVersion.Parse("1.1.0") };

        Assert.IsNull(FsReleaseUpdatePolicy.SelectLatestUpdate(candidate, current, FsReleaseChannel.Beta));
        Assert.AreEqual("1.1.0",
            FsReleaseUpdatePolicy.SelectLatestUpdate(candidate, current, FsReleaseChannel.Stable)?.ToString(),
            "正式渠道下同基线正式版比 Beta 版新，应作为可选更新");
    }
}
