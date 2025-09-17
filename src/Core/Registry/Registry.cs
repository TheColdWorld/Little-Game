namespace TheColdWorld.LittleGame.Core.Registry;
public abstract class Registry<T> : DefaultedRegistry<T>
{
    protected Registry(Identifier identifier, DefaultedRegistry<DefaultedRegistry>? parent) : base(identifier, parent)
    {
    }

    protected override T? DefaultValue => default;
}
