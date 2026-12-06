using System;

namespace Core.Modules.Stock.Domain.Entities.RestockOrder;

internal class RestockOrderMessage
{
    public Guid Id { get; init; }
    public Guid RestockOrderId { get; init; }
    public Guid CollaboratorId { get; init; }
    public string Sector { get; init; }
    public string Content { get; init; }
    public DateTime SentAt { get; init; }

    private RestockOrderMessage()
    {
    }

    public static RestockOrderMessage Create(Guid restockOrderId, Guid collaboratorId, string sector, string content, DateTime sentAt)
    {
        return new RestockOrderMessage
        {
            Id = Guid.NewGuid(),
            RestockOrderId = restockOrderId,
            CollaboratorId = collaboratorId,
            Sector = sector,
            Content = content,
            SentAt = sentAt
        };
    }
}
