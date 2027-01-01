using System;
using System.Collections.Generic;

namespace PCL.Core.Utils;

/// <summary>PCL CE FS 发布包的目标架构。</summary>
public enum FsReleaseArchitecture
{
    X64,
    Arm64,
}

/// <summary>PCL CE FS 发布资产命名与选择。</summary>
public static class FsReleaseAssets
{
    /// <summary>
    /// 获取版本与架构对应的发布资产文件名，
    /// 形如 <c>PCL2_CE_Beta_x64.exe</c>、<c>PCL2_CE_Release_ARM64.exe</c>。
    /// 资产前缀由版本所属渠道决定：Beta 版本用 <c>Beta</c>，其余用 <c>Release</c>。
    /// </summary>
    public static string GetExpectedAssetName(FsReleaseVersion version, FsReleaseArchitecture architecture)
    {
        ArgumentNullException.ThrowIfNull(version);

        string channel = version.IsBeta ? "Beta" : "Release";
        string arch = architecture switch
        {
            FsReleaseArchitecture.X64 => "x64",
            FsReleaseArchitecture.Arm64 => "ARM64",
            _ => throw new ArgumentOutOfRangeException(nameof(architecture), architecture, "不支持的架构"),
        };
        return $"PCL2_CE_{channel}_{arch}.exe";
    }

    /// <summary>从资产名列表中找出该版本与架构对应的资产名（忽略大小写）。</summary>
    public static bool TrySelectAssetName(IEnumerable<string> assetNames, FsReleaseVersion version,
        FsReleaseArchitecture architecture, out string? assetName)
    {
        ArgumentNullException.ThrowIfNull(assetNames);
        ArgumentNullException.ThrowIfNull(version);

        string expected = GetExpectedAssetName(version, architecture);
        foreach (string name in assetNames)
        {
            if (string.Equals(name, expected, StringComparison.OrdinalIgnoreCase))
            {
                assetName = name;
                return true;
            }
        }

        assetName = null;
        return false;
    }
}
