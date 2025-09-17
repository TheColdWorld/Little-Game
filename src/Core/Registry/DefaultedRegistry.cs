using System.Collections;
using System.Diagnostics;

namespace TheColdWorld.LittleGame.Core.Registry;
public abstract class DefaultedRegistry
{
    protected DefaultedRegistry(Identifier identifier) { this.identifier = identifier; }
    public abstract IReadOnlySet<Identifier> Identifiers { get; }
    public abstract bool Contains(Identifier id);
    protected bool _frozen = false;
    public bool IsFrozen => _frozen;
    public void Freeze() { _frozen = true; OnFreeze(); }
    protected virtual void OnFreeze() { }
    public void AssertFrozen() { if (IsFrozen) throw new InvalidOperationException("Registry is frozen"); }
    public readonly Identifier identifier;
}
[DebuggerDisplay("{ToString()}(frozen : {IsFrozen})")]
public abstract class DefaultedRegistry<T> : DefaultedRegistry, IEnumerable<T>
{
    protected abstract T? DefaultValue { get; }
    public T this[Identifier identifier] { get { AssertFrozen(); return GetOrThrow(identifier); } }
    public abstract T? Get(Identifier id);
    public abstract Identifier? GetID(T entry);
    public abstract IEnumerator<T> GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    public T GetOrThrow(Identifier id)
    {
        T? item = Get(id);
        return item is null ? throw new ArgumentException("Missing key in " + identifier + ": " + id) : item;
    }
    public abstract IReadOnlySet<KeyValuePair<Identifier, T>> EntrySet { get; }
    public void Register(Identifier identifier, T value)
    {
        AssertFrozen();
        if (Contains(identifier)) throw new ArgumentException($"Duplicate registration for key: {identifier}");
        Add(identifier, value);
    }
    protected abstract void Add(Identifier identifier, T value);
    protected readonly DefaultedRegistry<DefaultedRegistry>? parent;
    protected DefaultedRegistry(Identifier identifier, DefaultedRegistry<DefaultedRegistry>? parent) : base(identifier)
    {
        this.parent = parent;
        parent.Register(identifier, this);
    }
    public override String ToString() => $"{(parent is null ? "ROOT" : parent.identifier)} / {identifier}";
}
