namespace TheColdWorld.LittleGame.Core.Exceptions;

public class InvalidIdentifierException(string NameSpace, string Path, string message) : Exception($"Invaild Identifier({NameSpace}:{Path}) : {message}")
{ }
