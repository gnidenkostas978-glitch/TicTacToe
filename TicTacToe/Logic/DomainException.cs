namespace NoughtsCrosses.Logic;

/// <summary>Помилка бізнес-логіки з повідомленням, яке можна показати користувачу.</summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}


