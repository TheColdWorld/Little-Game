namespace TheColdWorld.LittleGame.Core;

public sealed class Environment : IEquatable<Environment>
{
    private Environment(string name) { Value = name; }
    public string Value { get; private set; }
    public static Environment CurrentEnvironment => _environment is null ? throw new InvalidOperationException("Game is not initlaized") : _environment;
    private static Environment? _environment = null;
    public static void SetEnvironment(Environment environment) => _environment = _environment is null ? environment : throw new InvalidOperationException("Game Environment was currently setted up");
    private readonly static Lazy<Environment> _client = new(() => new("CLIENT"));
    private readonly static Lazy<Environment> _server = new(() => new("SERVER"));
    public static Environment CLIENT => _client.Value;
    public static Environment SERVER => _server.Value;

    public override bool Equals(object? obj) => obj is null || obj is Environment e && Equals(e);
    public Boolean Equals(Environment? other) => other is not null && other == this;
    public override int GetHashCode() => HashCode.Combine(Value);
    public static bool operator ==(Environment? a, Environment? b) => a is null && b is null || a is not null && b is not null && a.Equals(b);
    public static bool operator !=(Environment? a, Environment? b) => !(a == b);
    public override String ToString()
    {
        int hash = GetHashCode();
        return $"Environment@{hash:X}:{Value}";
    }
}
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Delegate | AttributeTargets.Field, AllowMultiple = false)]
public sealed class EnvironmentAttribute : Attribute
{
    public EnvironmentAttribute(Environment environment) { this.environment = environment; }
    public EnvironmentAttribute(string name)
    {
        environment = name switch
        {
            "CLIENT" => Environment.CLIENT,
            "SERVER" => Environment.SERVER,
            _ => throw new ArgumentException("Illagal value:" + name, nameof(name)),
        };
    }
    public Environment environment;
}
