using System.Reflection;

namespace TheColdWorld.LittleGame.Core.Exceptions;

public class TypeNotFoundException(string TypeName, Assembly assembly) : Exception($"Cannot find type '{TypeName}' in Assembly '{assembly.FullName}'")
{
}
