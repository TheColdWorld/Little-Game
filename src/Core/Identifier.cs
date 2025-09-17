using System.Text.RegularExpressions;
using TheColdWorld.LittleGame.Core.Exceptions;

namespace TheColdWorld.LittleGame.Core;

public sealed partial class Identifier : IEquatable<Identifier>
{
    public Identifier(string name)
    {
        string[] parts = name.Split(':');
        if (parts.Length != 2) throw new ArgumentException("Identifier contains too much ':'", nameof(name));
        else
        {
            if (!IsNamespaceValid(parts[0])) throw new InvalidIdentifierException(parts[0], parts[1], "Non ['a-z','A-Z','_'] character");
            if (!IsPathValid(parts[1])) throw new InvalidIdentifierException(parts[0], parts[1], "Non ['a-z','A-Z','_','/'] character");
            _namespace = parts[0];
            _path = parts[1];
        }
    }
    public Identifier(string Namespace, string path)
    {
        if (!IsNamespaceValid(Namespace)) throw new InvalidIdentifierException(Namespace, path, "Non ['a-z','A-Z','_'] character");
        if (!IsPathValid(path)) throw new InvalidIdentifierException(Namespace, path, "Non ['a-z','A-Z','_','/'] character");
        _namespace = Namespace;
        _path = path;
    }
    private readonly string _namespace;
    private readonly string _path;
    public string NameSpace => _namespace;
    public string Path => _path;
    private static bool IsNamespaceValid(string NameSpace) => !string.IsNullOrWhiteSpace(NameSpace) && NamespaceValidRegex().IsMatch(NameSpace);
    private static bool IsPathValid(string NameSpace) => !string.IsNullOrWhiteSpace(NameSpace) && PathValidRegex().IsMatch(NameSpace);
    public override String ToString() => $"{_namespace}:{_path}";
    [GeneratedRegex(@"^[a-zA-Z_]*$")]
    private static partial Regex NamespaceValidRegex();
    [GeneratedRegex(@"^[a-zA-Z_/]*$")]
    private static partial Regex PathValidRegex();
    public static bool operator ==(Identifier a, Identifier b) => a._namespace == b._namespace && a._path == b._path;
    public static bool operator !=(Identifier a, Identifier b) => a._namespace != b._namespace || a._path != b._path;
    public override Boolean Equals(Object? obj) => obj is Identifier a && a == this;
    public bool Equals(Identifier? other) => other is not null && this == other;
    public override Int32 GetHashCode() => HashCode.Combine(this._namespace, this._path);

}
