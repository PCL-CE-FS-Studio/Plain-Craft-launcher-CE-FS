using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using PCL.Core.App;
using PCL.Core.App.Localization;
using PCL.Core.Utils;
using PCL.Network;
using PCL.Network.Loaders;

namespace PCL;

/// <summary>
/// 从 PCL CE FS 自己的 GitHub Releases 获取启动器更新。
/// 仅接受本仓库的发布标签（FS-*）、本仓库的下载地址与 GitHub 提供的 SHA256 校验值。
/// </summary>
public class UpdatesGitHubReleasesModel : IUpdateSource
{
    private const string ReleasesApi =
        "https://api.github.com/repos/PCL-CE-FS-Studio/Plain-Craft-launcher-CE-FS/releases?per_page=50";

    private static readonly TimeSpan CacheLifetime = TimeSpan.FromHours(1);

    private readonly object _cacheLock = new();
    private IReadOnlyList<FsReleaseEntry>? _entries;

    public string SourceName { get; set; } = "GitHub Releases";

    public bool IsAvailable() => true;

    public bool RefreshCache()
    {
        string json = Requester.FetchString(ReleasesApi, new RequestParam
        {
            Accept = "application/vnd.github+json",
            Timeout = 30000,
            Retries = 2,
        });

        if (!FsReleaseFeed.TryParseGitHubReleases(json, out IReadOnlyList<FsReleaseEntry> entries, out string? error))
            throw new InvalidOperationException($"{Lang.Text("Update.Error.FeedInvalid")} ({error})");

        _entries = entries;
        _WriteCache(json);
        return true;
    }

    public VersionDataModel GetLatestVersion(UpdateChannel channel, UpdateArch arch)
    {
        FsReleaseSelection selection = _SelectUpdate(channel, arch);
        return new VersionDataModel
        {
            VersionName = selection.Version.ToString(),
            VersionCode = 0,
            Sha256 = selection.Sha256,
            Source = SourceName,
            Changelog = selection.Changelog,
        };
    }

    public bool IsLatest(UpdateChannel channel, UpdateArch arch, SemVer currentVersion, int currentVersionCode)
    {
        // 版本判定使用 FsReleaseVersion（含 SP 与渠道规则），传入的 SemVer 仅用于满足接口。
        _ = currentVersion;
        _ = currentVersionCode;

        FsReleaseVersion current = _GetCurrentVersion();
        FsReleaseFeedError result = FsReleaseFeed.TrySelectUpdate(_GetEntries(), current, _ToChannel(channel),
            _ToArch(arch), out _);
        return result switch
        {
            FsReleaseFeedError.NoEligibleRelease => true,
            FsReleaseFeedError.None => false,
            // 资产缺失、校验值异常等属于错误，不能当成“有可用更新”，否则界面会先提示有更新再报错。
            _ => throw new InvalidOperationException(_GetErrorMessage(result)),
        };
    }

    public VersionAnnouncementDataModel GetAnnouncementList() => new()
    {
        Content = new List<VersionAnnouncementContentModel>(),
    };

    public List<ModLoader.LoaderBase> GetDownloadLoader(UpdateChannel channel, UpdateArch arch, string output)
    {
        FsReleaseSelection selection = _SelectUpdate(channel, arch);
        var file = new DownloadFile(new[] { selection.DownloadUrl }, output);
        return new List<ModLoader.LoaderBase>
        {
            new LoaderDownload(Lang.Text("Update.Task.DownloadFile"), new List<DownloadFile> { file }),
        };
    }

    private FsReleaseSelection _SelectUpdate(UpdateChannel channel, UpdateArch arch)
    {
        FsReleaseVersion current = _GetCurrentVersion();
        FsReleaseFeedError result = FsReleaseFeed.TrySelectUpdate(_GetEntries(), current, _ToChannel(channel),
            _ToArch(arch), out FsReleaseSelection? selection);
        if (result == FsReleaseFeedError.None && selection is not null) return selection;

        throw new InvalidOperationException(_GetErrorMessage(result));
    }

    private static string _GetErrorMessage(FsReleaseFeedError result) => result switch
    {
        FsReleaseFeedError.NoEligibleRelease => Lang.Text("Update.Error.NoAvailableRelease"),
        FsReleaseFeedError.AssetNotFound => Lang.Text("Update.Error.AssetNotFound"),
        FsReleaseFeedError.InvalidDownloadUrl => Lang.Text("Update.Error.DownloadUrlInvalid"),
        FsReleaseFeedError.MissingAssetDigest => Lang.Text("Update.Error.MissingAssetDigest"),
        FsReleaseFeedError.InvalidAssetDigest => Lang.Text("Update.Error.InvalidAssetDigest"),
        _ => Lang.Text("Update.Error.NoAvailableRelease"),
    };

    private IReadOnlyList<FsReleaseEntry> _GetEntries()
    {
        IReadOnlyList<FsReleaseEntry>? cached = _entries;
        if (cached is not null) return cached;

        lock (_cacheLock)
        {
            if (_entries is not null) return _entries;

            string cachePath = _CachePath();
            try
            {
                if (File.Exists(cachePath) &&
                    DateTime.UtcNow - File.GetLastWriteTimeUtc(cachePath) < CacheLifetime)
                {
                    string cachedJson = File.ReadAllText(cachePath, Encoding.UTF8);
                    if (FsReleaseFeed.TryParseGitHubReleases(cachedJson, out IReadOnlyList<FsReleaseEntry> entries, out _))
                    {
                        _entries = entries;
                        return entries;
                    }
                }
            }
            catch (Exception ex)
            {
                ModBase.Log(ex, "[Update] 读取 GitHub Releases 缓存失败");
            }

            RefreshCache();
            return _entries!;
        }
    }

    private static FsReleaseVersion _GetCurrentVersion()
    {
        if (!FsReleaseVersion.TryParse(ModBase.versionBaseName, out FsReleaseVersion? current) || current is null)
            throw new InvalidOperationException(Lang.Text("Update.Error.InvalidCurrentVersion", ModBase.versionBaseName));
        return current;
    }

    private static string _CachePath() => Path.Combine(ModBase.pathTemp, "Cache", "Update", "github-releases.json");

    private static void _WriteCache(string json)
    {
        try
        {
            string cachePath = _CachePath();
            Directory.CreateDirectory(Path.GetDirectoryName(cachePath)!);
            File.WriteAllText(cachePath, json, new UTF8Encoding(false));
        }
        catch (Exception ex)
        {
            ModBase.Log(ex, "[Update] 写入 GitHub Releases 缓存失败");
        }
    }

    private static FsReleaseChannel _ToChannel(UpdateChannel channel) =>
        channel == UpdateChannel.beta ? FsReleaseChannel.Beta : FsReleaseChannel.Stable;

    private static FsReleaseArchitecture _ToArch(UpdateArch arch) =>
        arch == UpdateArch.arm64 ? FsReleaseArchitecture.Arm64 : FsReleaseArchitecture.X64;
}
