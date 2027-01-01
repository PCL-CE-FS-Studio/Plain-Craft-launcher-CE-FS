using System;

namespace PCL.Core.Utils;

/// <summary>
/// PCL CE FS 发布版本号，格式为 <c>主.次.修订[-SPx][-渠道]</c>。
/// 与 SemVer 的区别：<c>-SPx</c> 是同一基线版本上的服务包，排在同基线的正式版之后；
/// 渠道后缀决定同一基线版本内的先后顺序，以及可接收的更新渠道。
/// </summary>
public sealed class FsReleaseVersion : IComparable<FsReleaseVersion>, IEquatable<FsReleaseVersion>
{
    private FsReleaseVersion(int major, int minor, int patch, int servicePack, bool isBeta, bool isHotfix,
        bool isEmergency)
    {
        Major = major;
        Minor = minor;
        Patch = patch;
        ServicePack = servicePack;
        IsBeta = isBeta;
        IsHotfix = isHotfix;
        IsEmergency = isEmergency;
    }

    public int Major { get; }
    public int Minor { get; }
    public int Patch { get; }

    /// <summary>服务包序号，0 表示不是服务包。</summary>
    public int ServicePack { get; }

    public bool IsBeta { get; }
    public bool IsHotfix { get; }
    public bool IsEmergency { get; }

    /// <summary>版本所属的更新渠道。</summary>
    public FsReleaseChannel Channel => IsBeta ? FsReleaseChannel.Beta : FsReleaseChannel.Stable;

    /// <summary>
    /// 同一基线版本与 SP 下的渠道权重：
    /// Beta(0) &lt; Beta-hotfix(1) &lt; Beta-emergency(2) &lt; 正式版(3) &lt; hotfix(4) &lt; emergency(5)。
    /// </summary>
    private int ChannelRank => IsBeta
        ? (IsEmergency ? 2 : IsHotfix ? 1 : 0)
        : (IsEmergency ? 5 : IsHotfix ? 4 : 3);

    /// <summary>解析不带 <c>FS-</c> 前缀的版本号文本。</summary>
    public static bool TryParse(string? text, out FsReleaseVersion? version)
    {
        version = null;
        if (string.IsNullOrWhiteSpace(text)) return false;

        string[] parts = text.Trim().Split('-');
        if (!_TryParseBase(parts[0], out int major, out int minor, out int patch)) return false;

        int servicePack = 0;
        int index = 1;
        if (index < parts.Length && parts[index].StartsWith("SP", StringComparison.OrdinalIgnoreCase))
        {
            if (!_TryParsePositive(parts[index][2..], out servicePack)) return false;
            index++;
        }

        string[] channelTokens = parts[index..];
        bool isBeta = false;
        bool isHotfix = false;
        bool isEmergency = false;

        if (channelTokens.Length > 2) return false;
        if (channelTokens.Length >= 1)
        {
            string first = channelTokens[0];
            if (string.Equals(first, "Beta", StringComparison.OrdinalIgnoreCase))
                isBeta = true;
            else if (string.Equals(first, "hotfix", StringComparison.OrdinalIgnoreCase))
                isHotfix = true;
            else if (string.Equals(first, "emergency", StringComparison.OrdinalIgnoreCase))
                isEmergency = true;
            else
                return false;
        }

        if (channelTokens.Length == 2)
        {
            string second = channelTokens[1];
            if (isBeta && string.Equals(second, "hotfix", StringComparison.OrdinalIgnoreCase))
                isHotfix = true;
            else if (isBeta && string.Equals(second, "emergency", StringComparison.OrdinalIgnoreCase))
                isEmergency = true;
            else
                return false;
        }

        version = new FsReleaseVersion(major, minor, patch, servicePack, isBeta, isHotfix, isEmergency);
        return true;
    }

    /// <summary>解析形如 <c>FS-1.1.0-Beta</c> 的发布标签；旧版 <c>vFS-*</c> 标签不受支持。</summary>
    public static bool TryParseTag(string? tag, out FsReleaseVersion? version)
    {
        version = null;
        if (string.IsNullOrWhiteSpace(tag)) return false;

        string text = tag.Trim();
        if (!text.StartsWith("FS-", StringComparison.OrdinalIgnoreCase)) return false;
        return TryParse(text[3..], out version);
    }

    public static FsReleaseVersion Parse(string text) =>
        TryParse(text, out FsReleaseVersion? version)
            ? version!
            : throw new FormatException($"无效的版本号：{text}");

    public static FsReleaseVersion ParseTag(string tag) =>
        TryParseTag(tag, out FsReleaseVersion? version)
            ? version!
            : throw new FormatException($"无效的发布标签：{tag}");

    /// <summary>仅比较基线版本号（主.次.修订），忽略 SP 与渠道。</summary>
    public int CompareBaseVersion(FsReleaseVersion other)
    {
        ArgumentNullException.ThrowIfNull(other);

        int compare = Major.CompareTo(other.Major);
        if (compare != 0) return compare;
        compare = Minor.CompareTo(other.Minor);
        if (compare != 0) return compare;
        return Patch.CompareTo(other.Patch);
    }

    public int CompareTo(FsReleaseVersion? other)
    {
        if (other is null) return 1;

        int compare = CompareBaseVersion(other);
        if (compare != 0) return compare;
        compare = ServicePack.CompareTo(other.ServicePack);
        if (compare != 0) return compare;
        return ChannelRank.CompareTo(other.ChannelRank);
    }

    public override string ToString()
    {
        string text = $"{Major}.{Minor}.{Patch}";
        if (ServicePack > 0) text += $"-SP{ServicePack}";
        if (IsBeta) text += "-Beta";
        if (IsHotfix) text += "-hotfix";
        if (IsEmergency) text += "-emergency";
        return text;
    }

    public bool Equals(FsReleaseVersion? other) => other is not null && CompareTo(other) == 0;

    public override bool Equals(object? obj) => Equals(obj as FsReleaseVersion);

    public override int GetHashCode() =>
        HashCode.Combine(Major, Minor, Patch, ServicePack, ChannelRank);

    public static bool operator ==(FsReleaseVersion? left, FsReleaseVersion? right) =>
        left is null ? right is null : left.Equals(right);

    public static bool operator !=(FsReleaseVersion? left, FsReleaseVersion? right) => !(left == right);

    public static bool operator <(FsReleaseVersion? left, FsReleaseVersion? right) =>
        left is null ? right is not null : left.CompareTo(right) < 0;

    public static bool operator >(FsReleaseVersion? left, FsReleaseVersion? right) =>
        left is not null && left.CompareTo(right) > 0;

    public static bool operator <=(FsReleaseVersion? left, FsReleaseVersion? right) =>
        left is null || left.CompareTo(right) <= 0;

    public static bool operator >=(FsReleaseVersion? left, FsReleaseVersion? right) =>
        left is null ? right is null : left.CompareTo(right) >= 0;

    private static bool _TryParseBase(string text, out int major, out int minor, out int patch)
    {
        major = minor = patch = 0;
        string[] segments = text.Split('.');
        if (segments.Length != 3) return false;
        return _TryParseNumber(segments[0], out major) &&
               _TryParseNumber(segments[1], out minor) &&
               _TryParseNumber(segments[2], out patch);
    }

    private static bool _TryParseNumber(string text, out int value)
    {
        value = 0;
        if (text.Length == 0) return false;
        if (text.Length > 1 && text[0] == '0') return false;
        foreach (char c in text)
            if (c is < '0' or > '9')
                return false;
        return int.TryParse(text, out value);
    }

    private static bool _TryParsePositive(string text, out int value)
    {
        if (!_TryParseNumber(text, out value)) return false;
        return value > 0;
    }
}
