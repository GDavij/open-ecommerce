using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Shipping.Infrastructure.Persistence;

/// <summary>
/// A child created with its own key and attached to an already tracked aggregate
/// is otherwise recorded as an update of a row that has not been inserted.
/// </summary>
internal static class AddedAggregate
{
    public static void Track(IShippingContext context, object entity)
    {
        if (context is DbContext database)
            database.Entry(entity).State = EntityState.Added;
    }
}
