using System.Collections;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace TheColdWorld.LittleGame.Core.Modding;

public class ModDepences :IList<ModDepences.ModDepence>
{
    public ModDepences(JsonArray array)
    {
        depences = new ModDepence[array.Count];
        for (int i = 0; i < array.Count; i++)
        {
            JsonObject dep = array[i]!.AsObject();
            if (!dep.ContainsKey("modid") || string.IsNullOrWhiteSpace((dep["modid"] as JsonValue)?.ToString())) throw new JsonException("missing modid");
            if (!dep.ContainsKey("version") || string.IsNullOrWhiteSpace((dep["version"] as JsonValue)?.ToString())) throw new JsonException("missing version");
            depences[i] = new(dep["modid"]!.AsValue()!.ToString(), ModVersionPredicate.Parse(dep["version"]!.AsValue()!.ToString()));
        }
    }
    public readonly ModDepence[] depences;

    public Int32 Count => ((ICollection<ModDepence>)depences).Count;

    public Boolean IsReadOnly => ((ICollection<ModDepence>)depences).IsReadOnly;

    public ModDepence this[Int32 index] { get => ((IList<ModDepence>)depences)[index]; set => ((IList<ModDepence>)depences)[index] = value; }

    public class ModDepence(string id, ModVersionPredicate predicate)
    {
        public string ModId => id;
        public ModVersionPredicate ModVersionPredicate => predicate;
    }

    public Int32 IndexOf(ModDepence item) => ((IList<ModDepence>)depences).IndexOf(item);
    public void Insert(Int32 index, ModDepence item) => ((IList<ModDepence>)depences).Insert(index, item);
    public void RemoveAt(Int32 index) => ((IList<ModDepence>)depences).RemoveAt(index);
    public void Add(ModDepence item) => ((ICollection<ModDepence>)depences).Add(item);
    public void Clear() => ((ICollection<ModDepence>)depences).Clear();
    public Boolean Contains(ModDepence item) => ((ICollection<ModDepence>)depences).Contains(item);
    public void CopyTo(ModDepence[] array, Int32 arrayIndex) => ((ICollection<ModDepence>)depences).CopyTo(array, arrayIndex);
    public Boolean Remove(ModDepence item) => ((ICollection<ModDepence>)depences).Remove(item);
    public IEnumerator<ModDepence> GetEnumerator() => ((IEnumerable<ModDepence>)depences).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => depences.GetEnumerator();
}
