using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PCL.Core.Utils;

namespace PCL.Core.Test;

[TestClass]
public class FsReleaseFeedTest
{
    private const string BaseUrl =
        "https://github.com/PCL-CE-FS-Studio/Plain-Craft-launcher-CE-FS/releases/download/";

    private const string Digest =
        "sha256:0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef";

    private const string DigestUpper =
        "sha256:0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF";

    private static string _SampleFeed() => $$"""
        [
          {
            "tag_name": "vFS-2.15.3",
            "draft": false,
            "body": "legacy",
            "assets": [
              { "name": "PCL2_CE_Beta_x64.exe", "browser_download_url": "{{BaseUrl}}vFS-2.15.3/PCL2_CE_Beta_x64.exe", "digest": "{{Digest}}" }
            ]
          },
          {
            "tag_name": "FS-1.2.0",
            "draft": true,
            "body": "draft",
            "assets": []
          },
          {
            "tag_name": "FS-1.1.0-Beta",
            "draft": false,
            "body": "beta notes",
            "assets": []
          },
          {
            "tag_name": "FS-1.2.0-Beta",
            "draft": false,
            "body": "new beta",
            "assets": [
              { "name": "PCL2_CE_Beta_x64.exe", "browser_download_url": "{{BaseUrl}}FS-1.2.0-Beta/PCL2_CE_Beta_x64.exe", "digest": "{{Digest}}" },
              { "name": "PCL2_CE_Beta_ARM64.exe", "browser_download_url": "{{BaseUrl}}FS-1.2.0-Beta/PCL2_CE_Beta_ARM64.exe", "digest": "{{Digest}}" }
            ]
          },
          {
            "tag_name": "FS-1.1.1",
            "draft": false,
            "body": "stable patch",
            "assets": [
              { "name": "PCL2_CE_Release_x64.exe", "browser_download_url": "{{BaseUrl}}FS-1.1.1/PCL2_CE_Release_x64.exe", "digest": "{{DigestUpper}}" },
              { "name": "PCL2_CE_Release_ARM64.exe", "browser_download_url": "{{BaseUrl}}FS-1.1.1/PCL2_CE_Release_ARM64.exe", "digest": "{{Digest}}" }
            ]
          },
          {
            "tag_name": "FS-1.1.0",
            "draft": false,
            "body": "same base stable",
            "assets": [
              { "name": "PCL2_CE_Release_x64.exe", "browser_download_url": "{{BaseUrl}}FS-1.1.0/PCL2_CE_Release_x64.exe", "digest": "{{Digest}}" },
              { "name": "PCL2_CE_Release_ARM64.exe", "browser_download_url": "{{BaseUrl}}FS-1.1.0/PCL2_CE_Release_ARM64.exe", "digest": "{{Digest}}" }
            ]
          }
        ]
        """;

    private static string _SingleBetaFeed(string? downloadUrl, string? digest)
    {
        string urlJson = downloadUrl is null ? "null" : $"\"{downloadUrl}\"";
        string digestJson = digest is null ? "null" : $"\"{digest}\"";
        return $$"""
            [
              {
                "tag_name": "FS-1.2.0-Beta",
                "draft": false,
                "body": "beta",
                "assets": [
                  { "name": "PCL2_CE_Beta_x64.exe", "browser_download_url": {{urlJson}}, "digest": {{digestJson}} }
                ]
              }
            ]
            """;
    }

    [TestMethod]
    public void Parse_SkipsDraftsAndLegacyTags()
    {
        Assert.IsTrue(FsReleaseFeed.TryParseGitHubReleases(_SampleFeed(), out var entries, out string? error),
            error);

        Assert.AreEqual(4, entries.Count);
        Assert.IsFalse(entries.Any(entry => entry.Version.Major == 2), "旧版 vFS-* 标签应被忽略");
        Assert.IsFalse(entries.Any(entry => entry.Version.ToString() == "1.2.0"), "draft 应被忽略");
        CollectionAssert.Contains(entries.Select(entry => entry.Version.ToString()).ToList(), "1.2.0-Beta");
        CollectionAssert.Contains(entries.Select(entry => entry.Version.ToString()).ToList(), "1.1.1");
    }

    [TestMethod]
    public void Parse_RejectsInvalidJson()
    {
        Assert.IsFalse(FsReleaseFeed.TryParseGitHubReleases("{not json", out var entries, out string? error));
        Assert.IsNotNull(error);
        Assert.AreEqual(0, entries.Count);

        Assert.IsFalse(FsReleaseFeed.TryParseGitHubReleases("", out _, out _));
        Assert.IsFalse(FsReleaseFeed.TryParseGitHubReleases(null, out _, out _));
    }

    [TestMethod]
    public void SelectUpdate_BetaChannel_PicksNewerBetaWithMatchingArch()
    {
        Assert.IsTrue(FsReleaseFeed.TryParseGitHubReleases(_SampleFeed(), out var entries, out _));
        FsReleaseVersion current = FsReleaseVersion.Parse("1.1.0-Beta");

        FsReleaseFeedError result = FsReleaseFeed.TrySelectUpdate(entries, current, FsReleaseChannel.Beta,
            FsReleaseArchitecture.X64, out FsReleaseSelection? selection);

        Assert.AreEqual(FsReleaseFeedError.None, result);
        Assert.IsNotNull(selection);
        Assert.AreEqual("1.2.0-Beta", selection!.Version.ToString());
        Assert.AreEqual("PCL2_CE_Beta_x64.exe", selection.AssetName);
        Assert.AreEqual(Digest["sha256:".Length..], selection.Sha256);
        Assert.AreEqual("new beta", selection.Changelog);
        Assert.AreEqual($"{BaseUrl}FS-1.2.0-Beta/PCL2_CE_Beta_x64.exe", selection.DownloadUrl);
    }

    [TestMethod]
    public void SelectUpdate_StableChannel_IgnoresBetaAndNormalizesDigest()
    {
        Assert.IsTrue(FsReleaseFeed.TryParseGitHubReleases(_SampleFeed(), out var entries, out _));
        FsReleaseVersion current = FsReleaseVersion.Parse("1.1.0");

        FsReleaseFeedError result = FsReleaseFeed.TrySelectUpdate(entries, current, FsReleaseChannel.Stable,
            FsReleaseArchitecture.X64, out FsReleaseSelection? selection);

        Assert.AreEqual(FsReleaseFeedError.None, result);
        Assert.IsNotNull(selection);
        Assert.AreEqual("1.1.1", selection!.Version.ToString());
        Assert.AreEqual("PCL2_CE_Release_x64.exe", selection.AssetName);
        Assert.AreEqual(Digest["sha256:".Length..], selection.Sha256, "SHA256 应统一为小写");
    }

    [TestMethod]
    public void SelectUpdate_ReturnsNoEligibleRelease_WhenNothingNewer()
    {
        Assert.IsTrue(FsReleaseFeed.TryParseGitHubReleases(_SampleFeed(), out var entries, out _));
        FsReleaseVersion current = FsReleaseVersion.Parse("2.0.0");

        FsReleaseFeedError result = FsReleaseFeed.TrySelectUpdate(entries, current, FsReleaseChannel.Stable,
            FsReleaseArchitecture.X64, out FsReleaseSelection? selection);

        Assert.AreEqual(FsReleaseFeedError.NoEligibleRelease, result);
        Assert.IsNull(selection);
    }

    [TestMethod]
    public void SelectUpdate_FailsOnMissingArchitectureAsset()
    {
        Assert.IsTrue(FsReleaseFeed.TryParseGitHubReleases(
            _SingleBetaFeed($"{BaseUrl}FS-1.2.0-Beta/PCL2_CE_Beta_x64.exe", Digest), out var entries, out _));

        FsReleaseFeedError result = FsReleaseFeed.TrySelectUpdate(entries, FsReleaseVersion.Parse("1.1.0-Beta"),
            FsReleaseChannel.Beta, FsReleaseArchitecture.Arm64, out FsReleaseSelection? selection);

        Assert.AreEqual(FsReleaseFeedError.AssetNotFound, result);
        Assert.IsNull(selection);
    }

    [TestMethod]
    public void SelectUpdate_RejectsUntrustedDownloadUrl()
    {
        string[] untrustedUrls =
        [
            "http://github.com/PCL-CE-FS-Studio/Plain-Craft-launcher-CE-FS/releases/download/FS-1.2.0-Beta/PCL2_CE_Beta_x64.exe",
            "https://evil.example/PCL2_CE_Beta_x64.exe",
            "https://github.com/other-owner/other-repo/releases/download/FS-1.2.0-Beta/PCL2_CE_Beta_x64.exe",
            "",
        ];

        foreach (string url in untrustedUrls)
        {
            Assert.IsTrue(FsReleaseFeed.TryParseGitHubReleases(_SingleBetaFeed(url, Digest), out var entries, out _),
                $"解析失败：{url}");
            FsReleaseFeedError result = FsReleaseFeed.TrySelectUpdate(entries, FsReleaseVersion.Parse("1.1.0-Beta"),
                FsReleaseChannel.Beta, FsReleaseArchitecture.X64, out FsReleaseSelection? selection);
            Assert.AreEqual(FsReleaseFeedError.InvalidDownloadUrl, result, $"应拒绝下载地址：{url}");
            Assert.IsNull(selection);
        }
    }

    [TestMethod]
    public void SelectUpdate_RejectsMissingOrInvalidDigest()
    {
        string validUrl = $"{BaseUrl}FS-1.2.0-Beta/PCL2_CE_Beta_x64.exe";

        Assert.IsTrue(FsReleaseFeed.TryParseGitHubReleases(_SingleBetaFeed(validUrl, null), out var noDigest, out _));
        Assert.AreEqual(FsReleaseFeedError.MissingAssetDigest, FsReleaseFeed.TrySelectUpdate(noDigest,
            FsReleaseVersion.Parse("1.1.0-Beta"), FsReleaseChannel.Beta, FsReleaseArchitecture.X64, out _));

        string[] invalidDigests =
        [
            "md5:0123456789abcdef0123456789abcdef",
            "sha256:0189abcdef",
            "sha256:zzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzz",
        ];

        foreach (string digest in invalidDigests)
        {
            Assert.IsTrue(FsReleaseFeed.TryParseGitHubReleases(_SingleBetaFeed(validUrl, digest), out var entries, out _),
                $"解析失败：{digest}");
            FsReleaseFeedError result = FsReleaseFeed.TrySelectUpdate(entries,
                FsReleaseVersion.Parse("1.1.0-Beta"), FsReleaseChannel.Beta, FsReleaseArchitecture.X64, out _);
            Assert.AreEqual(FsReleaseFeedError.InvalidAssetDigest, result, $"应拒绝校验值：{digest}");
        }
    }

    [TestMethod]
    public void SelectUpdate_IgnoresLegacyReleasesWithMissingOrMismatchedAssets()
    {
        string feed = $$"""
            [
              {
                "tag_name": "FS-1.1.0-Beta-emergency",
                "draft": false,
                "body": "legacy",
                "assets": [
                  { "name": "Plain.Craft.Launcher.2.zip", "browser_download_url": "{{BaseUrl}}FS-1.1.0-Beta-emergency/Plain.Craft.Launcher.2.zip", "digest": "{{Digest}}" },
                  { "name": "PCL2_CE_Release_x64.exe", "browser_download_url": "{{BaseUrl}}FS-1.1.0-Beta-emergency/PCL2_CE_Release_x64.exe", "digest": "{{Digest}}" }
                ]
              },
              {
                "tag_name": "FS-1.1.0-Beta",
                "draft": false,
                "body": "legacy",
                "assets": [
                  { "name": "Plain.Craft.Launcher.2.zip", "browser_download_url": "{{BaseUrl}}FS-1.1.0-Beta/Plain.Craft.Launcher.2.zip", "digest": "{{Digest}}" }
                ]
              }
            ]
            """;

        Assert.IsTrue(FsReleaseFeed.TryParseGitHubReleases(feed, out var entries, out _));

        FsReleaseFeedError betaResult = FsReleaseFeed.TrySelectUpdate(entries, FsReleaseVersion.Parse("1.1.0-Beta"),
            FsReleaseChannel.Beta, FsReleaseArchitecture.X64, out FsReleaseSelection? betaSelection);
        Assert.AreEqual(FsReleaseFeedError.NoEligibleRelease, betaResult, "不合规的旧发布不应被当成可用更新");
        Assert.IsNull(betaSelection);

        FsReleaseFeedError stableResult = FsReleaseFeed.TrySelectUpdate(entries, FsReleaseVersion.Parse("1.1.0"),
            FsReleaseChannel.Stable, FsReleaseArchitecture.X64, out FsReleaseSelection? stableSelection);
        Assert.AreEqual(FsReleaseFeedError.NoEligibleRelease, stableResult);
        Assert.IsNull(stableSelection);
    }

    [TestMethod]
    public void SelectUpdate_FallsBackToOlderCompliantRelease()
    {
        string feed = $$"""
            [
              {
                "tag_name": "FS-1.2.0-Beta",
                "draft": false,
                "body": "mismatched channel assets",
                "assets": [
                  { "name": "PCL2_CE_Release_x64.exe", "browser_download_url": "{{BaseUrl}}FS-1.2.0-Beta/PCL2_CE_Release_x64.exe", "digest": "{{Digest}}" }
                ]
              },
              {
                "tag_name": "FS-1.1.1-Beta",
                "draft": false,
                "body": "usable beta",
                "assets": [
                  { "name": "PCL2_CE_Beta_x64.exe", "browser_download_url": "{{BaseUrl}}FS-1.1.1-Beta/PCL2_CE_Beta_x64.exe", "digest": "{{Digest}}" },
                  { "name": "PCL2_CE_Beta_ARM64.exe", "browser_download_url": "{{BaseUrl}}FS-1.1.1-Beta/PCL2_CE_Beta_ARM64.exe", "digest": "{{Digest}}" }
                ]
              }
            ]
            """;

        Assert.IsTrue(FsReleaseFeed.TryParseGitHubReleases(feed, out var entries, out _));

        FsReleaseFeedError x64Result = FsReleaseFeed.TrySelectUpdate(entries, FsReleaseVersion.Parse("1.1.0-Beta"),
            FsReleaseChannel.Beta, FsReleaseArchitecture.X64, out FsReleaseSelection? x64Selection);
        Assert.AreEqual(FsReleaseFeedError.None, x64Result);
        Assert.IsNotNull(x64Selection);
        Assert.AreEqual("1.1.1-Beta", x64Selection!.Version.ToString());
        Assert.AreEqual("PCL2_CE_Beta_x64.exe", x64Selection.AssetName);

        FsReleaseFeedError arm64Result = FsReleaseFeed.TrySelectUpdate(entries, FsReleaseVersion.Parse("1.1.0-Beta"),
            FsReleaseChannel.Beta, FsReleaseArchitecture.Arm64, out FsReleaseSelection? arm64Selection);
        Assert.AreEqual(FsReleaseFeedError.None, arm64Result);
        Assert.IsNotNull(arm64Selection);
        Assert.AreEqual("1.1.1-Beta", arm64Selection!.Version.ToString());
        Assert.AreEqual("PCL2_CE_Beta_ARM64.exe", arm64Selection.AssetName);
    }
}
