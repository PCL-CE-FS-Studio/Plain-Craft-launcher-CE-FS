using System;
using System.Collections.Generic;

namespace PCL.Core.Utils;

/// <summary>PCL CE FS 的更新渠道。</summary>
public enum FsReleaseChannel
{
    /// <summary>正式渠道，只接收非 Beta 的版本。</summary>
    Stable,

    /// <summary>公测渠道，接收更新的 Beta 版本，以及基线版本号递增的正式版本。</summary>
    Beta,
}

/// <summary>根据当前版本与更新渠道从候选版本中挑选可更新版本。</summary>
public static class FsReleaseUpdatePolicy
{
    /// <summary>
    /// 判断 <paramref name="candidate"/> 是否应推送给运行 <paramref name="current"/> 的渠道用户。
    /// </summary>
    /// <remarks>
    /// 正式渠道只接收非 Beta 版本且必须比当前版本新。
    /// Beta 渠道接收所有更新的 Beta 版本（含 Beta-hotfix、Beta-emergency）；
    /// 非 Beta 版本仅在基线版本号（主.次.修订）严格大于当前版本时接收，
    /// 因此同一基线版本从 Beta 转正不会把 Beta 用户拉回正式版。
    /// </remarks>
    public static bool IsEligibleUpdate(FsReleaseVersion candidate, FsReleaseVersion current, FsReleaseChannel channel)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        ArgumentNullException.ThrowIfNull(current);

        if (candidate.CompareTo(current) <= 0) return false;
        if (channel == FsReleaseChannel.Stable) return !candidate.IsBeta;

        return candidate.IsBeta || candidate.CompareBaseVersion(current) > 0;
    }

    /// <summary>
    /// 从候选版本中选出应推送给当前版本的最新版本；没有可更新版本时返回 <c>null</c>。
    /// </summary>
    public static FsReleaseVersion? SelectLatestUpdate(IEnumerable<FsReleaseVersion> candidates,
        FsReleaseVersion current, FsReleaseChannel channel)
    {
        ArgumentNullException.ThrowIfNull(candidates);
        ArgumentNullException.ThrowIfNull(current);

        FsReleaseVersion? best = null;
        foreach (FsReleaseVersion candidate in candidates)
        {
            if (candidate is null || !IsEligibleUpdate(candidate, current, channel)) continue;
            if (best is null || candidate.CompareTo(best) > 0) best = candidate;
        }

        return best;
    }
}
