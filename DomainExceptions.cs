namespace ParkingLotAPI.Domain.Exceptions;

public class NoAvailableSpotException : Exception
{
    public NoAvailableSpotException(string message) : base(message) { }
}

public class TicketNotFoundException : Exception
{
    public TicketNotFoundException(int ticketId) : base($"Ticket with id {ticketId} was not found.") { }
}

public class TicketAlreadyClosedException : Exception
{
    public TicketAlreadyClosedException(int ticketId) : base($"Ticket with id {ticketId} was not found.") { }
}

public class SpotAlreadyOccupiedException : Exception
{
    public SpotAlreadyOccupiedException(string message) : base(message) { }
}

public class SpotAlreadyFreeException : Exception
{
    public SpotAlreadyFreeException(string message) : base(message) { }
}
