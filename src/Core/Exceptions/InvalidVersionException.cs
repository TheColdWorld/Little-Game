namespace TheColdWorld.LittleGame.Core.Exceptions;

public class InvalidVersionException : ArgumentException
{
    public InvalidVersionException(string message, string paramName) : base(message, paramName) { }
    public InvalidVersionException(string message, string paramName, Exception innerException) : base(message, paramName, innerException) { }
    public InvalidVersionException(Exception innerException, string paramName) : base(innerException.Message, paramName, innerException) { }
}
