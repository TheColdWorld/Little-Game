using System.Text.RegularExpressions;
using TheColdWorld.LittleGame.Core.Exceptions;

namespace TheColdWorld.LittleGame.Core.Modding;

public sealed partial class ModVersion : IComparable<ModVersion>, IEquatable<ModVersion>
{
    private readonly uint major;
    private readonly uint minor;
    private readonly uint patch;
    private readonly string? prefix;
    private readonly uint? prefixNumber;
    private uint Major => major;
    private uint Minor => minor;
    private uint Patch => patch;
    private string? Prefix => prefix;
    private uint? PrefixNumber => prefixNumber;
    public static readonly Regex VersionRegex = ParseVersion();

    [GeneratedRegex(@"^(?<major>\d+)\.(?<minor>\d+)\.(?<patch>\d+)(?:-(?<prefix>[a-zA-Z]+)(?<preNumber>\d*))?$", RegexOptions.Compiled)]
    internal static partial Regex ParseVersion();
    public ModVersion(uint major, uint minor, uint patch, string? prefix)
    {
        this.major = major;
        this.minor = minor;
        this.patch = patch;
        (this.prefix, this.prefixNumber) = prefix is null ? (null, null) : ProcessPrefix(prefix);
        if (prefixNumber == 0) prefixNumber = null;
        ValidatePrefix(this.prefix, nameof(prefix));
    }
    public ModVersion(string versionString)
    {
        var match = VersionRegex.Match(versionString);
        if (!match.Success) throw new FormatException($"Invalid version format: {versionString}");
        major = uint.Parse(match.Groups["major"].Value);
        minor = uint.Parse(match.Groups["minor"].Value);
        patch = uint.Parse(match.Groups["patch"].Value);
        if (match.Groups["prefix"].Success)
        {
            (prefix, prefixNumber) = ProcessPrefix(match.Groups["prefix"].Value);
            if (match.Groups["preNumber"].Success && !string.IsNullOrEmpty(match.Groups["preNumber"].Value))
            {
                prefixNumber = uint.Parse(match.Groups["preNumber"].Value);
            }
        }
        if (prefixNumber == 0) prefixNumber = null;
        ValidatePrefix(prefix, nameof(versionString));
    }
    internal static void ValidatePrefix(string? prefix, string? paramName = null)
    {
        if (prefix is not null) switch (prefix.ToLower())
            {
                case "alpha": break;
                case "beta": break;
                case "rc": break;
                case "release": break;
                case "hotfix": break;
                default: throw new InvalidVersionException("prefix must be the follows:[alpha,beta,rc,release,hotfix]", paramName ?? nameof(prefix));
            }
    }
    internal static (string?, uint?) ProcessPrefix(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return (null, null);
        int index = input.Length;
        for (int i = input.Length - 1; i >= 0; i--)
        {
            if (!char.IsNumber(input[i])) break;
            index = i;
        }
        if (index == 0) return (string.Empty, uint.Parse(input));
        if (index == input.Length) return (input, null);
        return (input[..index], uint.Parse(input[index..]));
    }

    public int CompareTo(ModVersion? value)
    {
        if (value is null) throw new ArgumentNullException(nameof(value), "Version must be not null");
        int majorCompare = major.CompareTo(value.major);
        if (majorCompare != 0) return majorCompare;
        int minorCompare = minor.CompareTo(value.minor);
        if (minorCompare != 0) return minorCompare;
        int patchCompare = patch.CompareTo(value.patch);
        if (patchCompare != 0) return patchCompare;
        string? prefix1 = prefix?.ToLower(), prefix2 = value.prefix?.ToLower();
        return prefix1 == prefix2
            ? Nullable.Compare(this.prefixNumber, value.prefixNumber)
            : prefix1 is null && prefix2 is not null
                ? prefix2 == "release"
                    ? 0
                    : -1
                : prefix1 is not null && prefix2 is null
                    ? prefix1 == "release"
                        ? 0
                        : 1
                    : ComparePrefix(prefix1!, prefix2!);
    }
    internal static int ComparePrefix(string a, string b)
    {
        Dictionary<string, int> priorityMap = new()
        {
            { "alpha", 0 },
            { "beta", 1 },
            { "rc", 2 },
            { "release", 3 },
            { "hotfix", 4 },
            {string.Empty,3 }
        };
        return priorityMap[a.ToLower()].CompareTo(priorityMap[b.ToLower()]);
    }
    public Boolean Equals(ModVersion? other) => CompareTo(other) == 0;

    public override bool Equals(object? obj) => obj is not null && Equals(obj as ModVersion);
    public override int GetHashCode() => HashCode.Combine(major, minor, patch, prefix, prefixNumber);
    public override string ToString() => string.IsNullOrEmpty(prefix)
            ? $"{major}.{minor}.{patch}"
            : prefixNumber.HasValue
                ? $"{major}.{minor}.{patch}-{prefix}{prefixNumber.Value}"
                : $"{major}.{minor}.{patch}-{prefix}";
    public static bool operator ==(ModVersion a, ModVersion b) => a.Equals(b);
    public static bool operator !=(ModVersion a, ModVersion b) => !a.Equals(b);
    public static bool operator >(ModVersion a, ModVersion b) => a.CompareTo(b) > 0;
    public static bool operator <(ModVersion a, ModVersion b) => a.CompareTo(b) < 0;
    public static bool operator >=(ModVersion a, ModVersion b) => a.CompareTo(b) >= 0;
    public static bool operator <=(ModVersion a, ModVersion b) => a.CompareTo(b) <= 0;
}
