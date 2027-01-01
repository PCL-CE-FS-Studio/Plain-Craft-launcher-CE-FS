using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PCL.Core.Utils;

namespace PCL.Core.Test;

[TestClass]
public class FsReleaseVersionTest
{
    [TestMethod]
    public void Parse_BasicVersion()
    {
        FsReleaseVersion version = FsReleaseVersion.Parse("1.2.3");

        Assert.AreEqual(1, version.Major);
        Assert.AreEqual(2, version.Minor);
        Assert.AreEqual(3, version.Patch);
        Assert.AreEqual(0, version.ServicePack);
        Assert.IsFalse(version.IsBeta);
        Assert.IsFalse(version.IsHotfix);
        Assert.IsFalse(version.IsEmergency);
        Assert.AreEqual(FsReleaseChannel.Stable, version.Channel);
        Assert.AreEqual("1.2.3", version.ToString());
    }

    [TestMethod]
    public void Parse_ServicePackAndChannels()
    {
        FsReleaseVersion servicePack = FsReleaseVersion.Parse("1.1.0-SP2");
        Assert.AreEqual(2, servicePack.ServicePack);
        Assert.AreEqual("1.1.0-SP2", servicePack.ToString());

        FsReleaseVersion beta = FsReleaseVersion.Parse("1.1.0-Beta");
        Assert.IsTrue(beta.IsBeta);
        Assert.IsFalse(beta.IsHotfix);
        Assert.IsFalse(beta.IsEmergency);
        Assert.AreEqual(FsReleaseChannel.Beta, beta.Channel);
        Assert.AreEqual("1.1.0-Beta", beta.ToString());

        FsReleaseVersion betaHotfix = FsReleaseVersion.Parse("1.1.0-SP1-Beta-hotfix");
        Assert.AreEqual(1, betaHotfix.ServicePack);
        Assert.IsTrue(betaHotfix.IsBeta);
        Assert.IsTrue(betaHotfix.IsHotfix);
        Assert.IsFalse(betaHotfix.IsEmergency);
        Assert.AreEqual("1.1.0-SP1-Beta-hotfix", betaHotfix.ToString());

        FsReleaseVersion betaEmergency = FsReleaseVersion.Parse("1.1.0-Beta-emergency");
        Assert.IsTrue(betaEmergency.IsBeta);
        Assert.IsFalse(betaEmergency.IsHotfix);
        Assert.IsTrue(betaEmergency.IsEmergency);
        Assert.AreEqual(FsReleaseChannel.Beta, betaEmergency.Channel);

        FsReleaseVersion hotfix = FsReleaseVersion.Parse("1.1.0-hotfix");
        Assert.IsFalse(hotfix.IsBeta);
        Assert.IsTrue(hotfix.IsHotfix);
        Assert.AreEqual(FsReleaseChannel.Stable, hotfix.Channel);
        Assert.AreEqual("1.1.0-hotfix", hotfix.ToString());

        FsReleaseVersion emergency = FsReleaseVersion.Parse("1.1.0-emergency");
        Assert.IsFalse(emergency.IsBeta);
        Assert.IsTrue(emergency.IsEmergency);
        Assert.AreEqual(FsReleaseChannel.Stable, emergency.Channel);
        Assert.AreEqual("1.1.0-emergency", emergency.ToString());
    }

    [TestMethod]
    public void Parse_IsCaseInsensitive_AndReturnsCanonicalText()
    {
        Assert.AreEqual("1.1.0-Beta", FsReleaseVersion.Parse("1.1.0-beta").ToString());
        Assert.AreEqual("1.1.0-SP1-Beta-hotfix", FsReleaseVersion.Parse("1.1.0-sp1-BETA-HOTFIX").ToString());
        Assert.AreEqual("1.1.0-emergency", FsReleaseVersion.Parse("1.1.0-EMERGENCY").ToString());
        Assert.AreEqual("1.1.0-SP3", FsReleaseVersion.Parse("1.1.0-sp3").ToString());
    }

    [TestMethod]
    public void TryParse_RejectsInvalidVersions()
    {
        string?[] invalid =
        [
            null, "", "   ",
            "1", "1.1", "1.1.0.0", "1.1.0-",
            "1.1.0-Foo", "1.1.0-Beta-Foo", "1.1.0-hotfix-emergency",
            "1.1.0-Beta-SP1", "1.1.0-SP", "1.1.0-SP0", "1.1.0-SP01",
            "1.1.0-SP1-SP2", "1.1.0-SP1-Beta-hotfix-emergency",
            "01.1.0", "1.01.0", "1.1.03", "1.2147483648.0",
            "1.1.0+meta", "FS-1.1.0",
        ];

        foreach (string? text in invalid)
        {
            Assert.IsFalse(FsReleaseVersion.TryParse(text, out FsReleaseVersion? parsed),
                $"应当拒绝：{text ?? "<null>"}");
            Assert.IsNull(parsed);
        }
    }

    [TestMethod]
    public void TryParseTag_AcceptsFsTags_AndRejectsLegacyTags()
    {
        Assert.IsTrue(FsReleaseVersion.TryParseTag("FS-1.1.0", out FsReleaseVersion? stable));
        Assert.AreEqual("1.1.0", stable!.ToString());
        Assert.IsTrue(FsReleaseVersion.TryParseTag("FS-1.2.0-Beta", out FsReleaseVersion? beta));
        Assert.AreEqual("1.2.0-Beta", beta!.ToString());
        Assert.IsTrue(FsReleaseVersion.TryParseTag("fs-1.1.0-SP1-Beta-hotfix", out FsReleaseVersion? spBeta));
        Assert.AreEqual("1.1.0-SP1-Beta-hotfix", spBeta!.ToString());

        string?[] invalid =
        [
            null, "", "1.1.0", "vFS-2.15.3", "vFS-2.15.3-Beta-1", "v21.5.0-FS",
            "FS-", "FS-1.1.0-Beta-1", "FS-1.1.0-Foo", "FS-v1.1.0",
        ];

        foreach (string? tag in invalid)
        {
            Assert.IsFalse(FsReleaseVersion.TryParseTag(tag, out FsReleaseVersion? parsed),
                $"应当拒绝：{tag ?? "<null>"}");
            Assert.IsNull(parsed);
        }
    }

    [TestMethod]
    public void Parse_ThrowsFormatException_OnInvalidInput()
    {
        Assert.ThrowsExactly<FormatException>(() => FsReleaseVersion.Parse("1.1"));
        Assert.ThrowsExactly<FormatException>(() => FsReleaseVersion.ParseTag("vFS-2.15.3"));
    }

    [TestMethod]
    public void Compare_OrdersChannelsAndServicePacksWithinBase()
    {
        string[] ordered =
        [
            "1.1.0-Beta",
            "1.1.0-Beta-hotfix",
            "1.1.0-Beta-emergency",
            "1.1.0",
            "1.1.0-hotfix",
            "1.1.0-emergency",
            "1.1.0-SP1-Beta",
            "1.1.0-SP1-Beta-hotfix",
            "1.1.0-SP1-Beta-emergency",
            "1.1.0-SP1",
            "1.1.0-SP1-hotfix",
            "1.1.0-SP1-emergency",
            "1.1.0-SP2-Beta",
            "1.1.0-SP2",
            "1.1.1-Beta",
            "1.1.1",
            "1.2.0-Beta",
            "1.2.0",
        ];

        for (int i = 0; i < ordered.Length - 1; i++)
        {
            FsReleaseVersion lower = FsReleaseVersion.Parse(ordered[i]);
            FsReleaseVersion higher = FsReleaseVersion.Parse(ordered[i + 1]);
            Assert.IsTrue(lower.CompareTo(higher) < 0, $"{ordered[i]} 应小于 {ordered[i + 1]}");
            Assert.IsTrue(lower < higher, $"{ordered[i]} 应小于 {ordered[i + 1]}（运算符）");
            Assert.IsTrue(higher > lower, $"{ordered[i + 1]} 应大于 {ordered[i]}（运算符）");
        }

        Assert.IsTrue(FsReleaseVersion.Parse("1.2.0").CompareTo(FsReleaseVersion.Parse("1.1.0-SP9")) > 0);
        Assert.IsTrue(FsReleaseVersion.Parse("1.1.1-Beta").CompareTo(FsReleaseVersion.Parse("1.1.0-SP9")) > 0);
    }

    [TestMethod]
    public void CompareBaseVersion_IgnoresServicePackAndChannels()
    {
        FsReleaseVersion beta = FsReleaseVersion.Parse("1.2.0-Beta");
        FsReleaseVersion servicePack = FsReleaseVersion.Parse("1.1.0-SP2");
        FsReleaseVersion sameBaseA = FsReleaseVersion.Parse("1.1.0-Beta");
        FsReleaseVersion sameBaseB = FsReleaseVersion.Parse("1.1.0-SP2-emergency");

        Assert.IsTrue(beta.CompareBaseVersion(servicePack) > 0);
        Assert.IsTrue(servicePack.CompareBaseVersion(beta) < 0);
        Assert.AreEqual(0, sameBaseA.CompareBaseVersion(sameBaseB));
    }

    [TestMethod]
    public void Equality_UsesCanonicalFields()
    {
        FsReleaseVersion betaUpper = FsReleaseVersion.Parse("1.1.0-Beta");
        FsReleaseVersion betaLower = FsReleaseVersion.Parse("1.1.0-beta");

        Assert.AreEqual(betaUpper, betaLower);
        Assert.AreEqual(betaUpper.GetHashCode(), betaLower.GetHashCode());
        Assert.IsTrue(betaUpper == betaLower);
        Assert.IsFalse(betaUpper != betaLower);
        Assert.AreNotEqual(FsReleaseVersion.Parse("1.1.0"), FsReleaseVersion.Parse("1.1.0-Beta"));
        Assert.IsTrue(FsReleaseVersion.Parse("1.1.0") != FsReleaseVersion.Parse("1.1.0-Beta"));
    }
}
