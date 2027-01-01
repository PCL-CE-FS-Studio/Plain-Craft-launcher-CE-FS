using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PCL.Core.Utils;

/// <summary>发布源中的单个版本记录。</summary>
public sealed class FsReleaseEntry
{
    public FsReleaseEntry(FsReleaseVersion version, string? changelog, IReadOnlyList<FsReleaseAssetInfo> assets)
    {
        Version = version;
        Changelog = changelog;
        Assets = assets;
    }

    public FsReleaseVersion Version { get; }
    public string? Changelog { get; }
    public IReadOnlyList<FsReleaseAssetInfo> Assets { get; }
}

/// <summary>发布源中的单个下载资产。</summary>
public sealed class FsReleaseAssetInfo
{
    public FsReleaseAssetInfo(string name, string? downloadUrl, string? digest)
    {
        Name = name;
        DownloadUrl = downloadUrl;
        Digest = digest;
    }

    public string Name { get; }
    public string? DownloadUrl { get; }
    public string? Digest { get; }
}

/// <summary>为当前版本与架构选出的可更新目标。</summary>
public sealed class FsReleaseSelection
{
    public FsReleaseSelection(FsReleaseVersion version, string changelog, string assetName, string downloadUrl,
        string sha256)
    {
        Version = version;
        Changelog = changelog;
        AssetName = assetName;
        DownloadUrl = downloadUrl;
        Sha256 = sha256;
    }

    public FsReleaseVersion Version { get; }
    public string Changelog { get; }
    public string AssetName { get; }
    public string DownloadUrl { get; }
    public string Sha256 { get; }
}

/// <summary>从发布列表中挑选更新时可能出现的错误。</summary>
public enum FsReleaseFeedError
{
    None,
    NoEligibleRelease,
    AssetNotFound,
    InvalidDownloadUrl,
    MissingAssetDigest,
    InvalidAssetDigest,
}

/// <summary>
/// 解析 PCL CE FS 的 GitHub Releases 响应并挑选更新目标。
/// 仅接受本仓库的 release 下载地址与 GitHub 提供的 SHA256 digest。
/// </summary>
public static class FsReleaseFeed
{
    /// <summary>允许的下载地址前缀，限定为本仓库的 GitHub Release 资产。</summary>
    public const string AllowedDownloadPrefix =
        "https://github.com/PCL-CE-FS-Studio/Plain-Craft-launcher-CE-FS/releases/download/";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    /// <summary>
    /// 解析 GitHub Releases API 返回的 JSON 数组；忽略 draft 与无法识别为 <c>FS-*</c> 的标签（例如旧版 <c>vFS-*</c>）。
    /// </summary>
    public static bool TryParseGitHubReleases(string? json, out IReadOnlyList<FsReleaseEntry> entries,
        out string? error)
    {
        entries = Array.Empty<FsReleaseEntry>();
        error = null;

        if (string.IsNullOrWhiteSpace(json))
        {
            error = "empty response";
            return false;
        }

        List<GitHubReleaseDto>? releases;
        try
        {
            releases = JsonSerializer.Deserialize<List<GitHubReleaseDto>>(json, JsonOptions);
        }
        catch (JsonException ex)
        {
            error = ex.Message;
            return false;
        }

        if (releases is null)
        {
            error = "response is not a release list";
            return false;
        }

        var result = new List<FsReleaseEntry>();
        foreach (GitHubReleaseDto release in releases)
        {
            if (release.Draft) continue;
            if (!FsReleaseVersion.TryParseTag(release.TagName, out FsReleaseVersion? version) || version is null)
                continue;

            var assets = new List<FsReleaseAssetInfo>();
            if (release.Assets is not null)
            {
                foreach (GitHubAssetDto asset in release.Assets)
                {
                    if (string.IsNullOrWhiteSpace(asset.Name)) continue;
                    assets.Add(new FsReleaseAssetInfo(asset.Name!, asset.BrowserDownloadUrl, asset.Digest));
                }
            }

            result.Add(new FsReleaseEntry(version, release.Body, assets));
        }

        entries = result;
        return true;
    }

    /// <summary>
    /// 按当前版本、更新渠道与目标架构选出应更新的版本及资产，并校验下载地址与 SHA256 校验值。
    /// </summary>
    public static FsReleaseFeedError TrySelectUpdate(IReadOnlyList<FsReleaseEntry> entries,
        FsReleaseVersion current, FsReleaseChannel channel, FsReleaseArchitecture architecture,
        out FsReleaseSelection? selection)
    {
        selection = null;
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentNullException.ThrowIfNull(current);

        FsReleaseEntry? best = null;
        foreach (FsReleaseEntry entry in entries)
        {
            if (entry is null) continue;
            if (!FsReleaseUpdatePolicy.IsEligibleUpdate(entry.Version, current, channel)) continue;
            if (best is null || entry.Version.CompareTo(best.Version) > 0) best = entry;
        }

        if (best is null) return FsReleaseFeedError.NoEligibleRelease;

        string expectedName = FsReleaseAssets.GetExpectedAssetName(best.Version, architecture);
        FsReleaseAssetInfo? asset = best.Assets.FirstOrDefault(a =>
            string.Equals(a.Name, expectedName, StringComparison.OrdinalIgnoreCase));
        if (asset is null) return FsReleaseFeedError.AssetNotFound;

        if (string.IsNullOrWhiteSpace(asset.DownloadUrl) ||
            !asset.DownloadUrl.StartsWith(AllowedDownloadPrefix, StringComparison.OrdinalIgnoreCase))
            return FsReleaseFeedError.InvalidDownloadUrl;

        if (string.IsNullOrWhiteSpace(asset.Digest)) return FsReleaseFeedError.MissingAssetDigest;
        if (!_TryNormalizeSha256(asset.Digest, out string? sha256) || sha256 is null)
            return FsReleaseFeedError.InvalidAssetDigest;

        selection = new FsReleaseSelection(best.Version, best.Changelog ?? string.Empty, asset.Name,
            asset.DownloadUrl, sha256);
        return FsReleaseFeedError.None;
    }

    private static bool _TryNormalizeSha256(string digest, out string? sha256)
    {
        sha256 = null;
        string value = digest.Trim();
        const string prefix = "sha256:";
        if (!value.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) return false;

        value = value[prefix.Length..];
        if (value.Length != 64) return false;
        foreach (char c in value)
            if (!Uri.IsHexDigit(c))
                return false;

        sha256 = value.ToLowerInvariant();
        return true;
    }

    private sealed class GitHubReleaseDto
    {
        [JsonPropertyName("tag_name")] public string? TagName { get; set; }
        [JsonPropertyName("body")] public string? Body { get; set; }
        [JsonPropertyName("draft")] public bool Draft { get; set; }
        [JsonPropertyName("assets")] public List<GitHubAssetDto>? Assets { get; set; }
    }

    private sealed class GitHubAssetDto
    {
        [JsonPropertyName("name")] public string? Name { get; set; }
        [JsonPropertyName("browser_download_url")] public string? BrowserDownloadUrl { get; set; }
        [JsonPropertyName("digest")] public string? Digest { get; set; }
    }
}
