using Microsoft.VisualStudio.TestTools.UnitTesting;
using PCL.Core.Utils;

namespace PCL.Core.Test;

[TestClass]
public class FsReleaseAssetsTest
{
    [TestMethod]
    public void GetExpectedAssetName_UsesVersionChannelAndArchitecture()
    {
        Assert.AreEqual("PCL2_CE_Beta_x64.exe",
            FsReleaseAssets.GetExpectedAssetName(FsReleaseVersion.Parse("1.2.0-Beta"), FsReleaseArchitecture.X64));
        Assert.AreEqual("PCL2_CE_Beta_ARM64.exe",
            FsReleaseAssets.GetExpectedAssetName(FsReleaseVersion.Parse("1.2.0-Beta-hotfix"), FsReleaseArchitecture.Arm64));
        Assert.AreEqual("PCL2_CE_Release_x64.exe",
            FsReleaseAssets.GetExpectedAssetName(FsReleaseVersion.Parse("1.1.0"), FsReleaseArchitecture.X64));
        Assert.AreEqual("PCL2_CE_Release_ARM64.exe",
            FsReleaseAssets.GetExpectedAssetName(FsReleaseVersion.Parse("1.1.0-SP1-hotfix"), FsReleaseArchitecture.Arm64));
    }

    [TestMethod]
    public void TrySelectAssetName_FindsMatchingAsset()
    {
        FsReleaseVersion version = FsReleaseVersion.Parse("1.2.0-Beta");
        string[] assets =
        [
            "PCL2_CE_Beta_ARM64.exe",
            "PCL2_CE_Beta_x64.exe",
            "Plain.Craft.Launcher.2.zip",
        ];

        Assert.IsTrue(FsReleaseAssets.TrySelectAssetName(assets, version, FsReleaseArchitecture.X64, out string? x64));
        Assert.AreEqual("PCL2_CE_Beta_x64.exe", x64);

        Assert.IsTrue(FsReleaseAssets.TrySelectAssetName(assets, version, FsReleaseArchitecture.Arm64, out string? arm));
        Assert.AreEqual("PCL2_CE_Beta_ARM64.exe", arm);

        Assert.IsFalse(FsReleaseAssets.TrySelectAssetName(assets, FsReleaseVersion.Parse("1.2.0"), FsReleaseArchitecture.X64,
            out string? stable));
        Assert.IsNull(stable);
    }
}
