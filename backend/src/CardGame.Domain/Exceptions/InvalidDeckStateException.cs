namespace CardGame.Domain.Exceptions;

public sealed class InvalidDeckStateException : DomainException
{
    public InvalidDeckStateException(string message) : base(message) { }
}