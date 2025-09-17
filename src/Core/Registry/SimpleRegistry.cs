using System.Collections.Frozen;

namespace TheColdWorld.LittleGame.Core.Registry;

public class SimpleRegistry<T> : Registry<T>
{
    public SimpleRegistry(Identifier identifier, DefaultedRegistry<DefaultedRegistry>? parent) : base(identifier, parent) { }
    LinkedList<KeyValuePair<Identifier, T>> _temp = new();
    Dictionary<Identifier, T> _registery = null!;

    public override IReadOnlySet<Identifier> Identifiers => _frozen ? [.. _registery.Keys] : _temp.Select(s => s.Key).ToHashSet();

    public override IReadOnlySet<KeyValuePair<Identifier, T>> EntrySet => _frozen ? _registery.ToFrozenSet() : _temp.ToFrozenSet();

    public override bool Contains(Identifier id) => _frozen ? _registery.ContainsKey(id) : _temp.Any(s => s.Key == id);

    public override T? Get(Identifier id) => _frozen ? _registery.GetValueOrDefault(id, DefaultValue) : _temp.Where(c => c.Key == id).Select(s => s.Value).FirstOrDefault(DefaultValue);
    public override IEnumerator<T> GetEnumerator() => _frozen ? _registery.Values.GetEnumerator() : _temp.Select(s => s.Value).GetEnumerator();
    public override Identifier? GetID(T entry)
    {
        try
        {
            if (_frozen) foreach (var item in _registery)
                    if (item.Value.Equals(entry)) return item.Key;
                    else continue;
            else foreach (var item2 in _temp)
                    if (item2.Value.Equals(entry)) return item2.Key;
                    else continue;
        }
        catch { return null; }
        return null;
    }
    protected override void Add(Identifier identifier, T value)
    {
        _temp.AddLast(new KeyValuePair<Identifier, T>(identifier, value));
    }
    protected override void OnFreeze()
    {
        _registery = new(_temp.Count);
        foreach (var item in _temp)
            _registery.Add(item.Key, item.Value);
        _temp.Clear();
        _temp = null!;//zerofree _temp
    }
}
