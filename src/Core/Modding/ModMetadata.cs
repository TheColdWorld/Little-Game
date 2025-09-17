using System.Text;
using System.Text.Json.Nodes;
using TheColdWorld.LittleGame.Core.Modding.Initlaizers;

namespace TheColdWorld.LittleGame.Core.Modding;

public sealed class ModMetadata
{
    public ModMetadata(byte[] data)
    {
        JsonObject json = System.Text.Json.JsonSerializer.Deserialize<JsonObject>(Encoding.UTF8.GetString(data)) ?? throw new ArgumentException("Invaild Mod data");
        if (!json.ContainsKey("modid") || !((json["modid"] as JsonValue)?.TryGetValue(out string modid) ?? false)) throw new ArgumentException("missing modid");
        if (!json.ContainsKey("dependencies") || json["dependencies"] is not JsonArray) throw new ArgumentException("missing dependencies");
        JsonArray deps = (json["dependencies"] as JsonArray)!;
        if (deps.Any(d => d is not JsonObject)) throw new ArgumentException("missing dependencies");
        if (!json.ContainsKey("version") || !((json["version"] as JsonValue)?.TryGetValue(out string version) ?? false)) throw new ArgumentException("missing version");
        if (!json.ContainsKey("entrypoints") || json["entrypoints"] is not JsonObject) throw new ArgumentException("missing entrypoints");
        if (!json.ContainsKey("initlaizers") || json["initlaizers"] is not JsonObject) throw new ArgumentException("missing initlaizers");
        _version = new(version);
        _modid = modid.ToLower();
        _depences = new(deps);
        LinkedList<EntryPoint> tmp = new();
        foreach (var item in json["entrypoints"]!.AsObject())
        {
            if (item.Value is JsonValue jv && jv.TryGetValue(out string value))
            {
                tmp.AddLast(new EntryPoint(new(item.Key), value));
            }
        }
        entryPoints = [.. tmp];
        tmp.Clear();
        LinkedList<DeclaredInitlaizer> declaredInitlaizers = new();
        foreach (var item in json["initlaizers"]!.AsObject())
        {
            if (item.Value is JsonValue jv && jv.TryGetValue(out string value))
            {
                declaredInitlaizers.AddLast(new DeclaredInitlaizer(new(item.Key), value));
            }
        }
        this.declaredInitlaizers = [.. declaredInitlaizers];
        declaredInitlaizers.Clear();
    }
    private readonly ModVersion _version;
    public ModVersion Version => _version;
    private readonly string _modid;
    public string Modid => _modid;
    private readonly ModDepences _depences;
    public ModDepences ModDepences => _depences;
    private readonly EntryPoint[] entryPoints;
    public EntryPoint[] EntryPoints => entryPoints;
    private DeclaredInitlaizer[] declaredInitlaizers;
    public DeclaredInitlaizer[] DeclaredInitlaizers => declaredInitlaizers;
}
