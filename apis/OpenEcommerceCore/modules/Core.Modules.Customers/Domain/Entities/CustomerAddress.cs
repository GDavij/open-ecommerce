using System;
using Core.Modules.Customers.Domain.Enums;
using Core.Modules.Customers.Domain.Exceptions;

namespace Core.Modules.Customers.Domain.Entities;

internal class CustomerAddress
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; private set; }
    public Customer Customer { get; private set; } = default!;
    public CustomerAddressType Type { get; private set; }
    public string Street { get; private set; } = default!;
    public string Neighbourhood { get; private set; } = default!;
    public string State { get; private set; } = default!;
    public int ZipCode { get; private set; }
    public bool IsDefault { get; private set; }
    public DateTime CreatedAt { get; init; }

    private CustomerAddress()
    {
    }

    public static CustomerAddress Create(
        Guid customerId,
        CustomerAddressType type,
        string street,
        string neighbourhood,
        string state,
        int zipCode,
        bool isDefault = false,
        DateTime? createdAt = null)
    {
        if (string.IsNullOrWhiteSpace(street))
            throw new InvalidCustomerException("Street cannot be empty.");
        if (string.IsNullOrWhiteSpace(neighbourhood))
            throw new InvalidCustomerException("Neighbourhood cannot be empty.");
        if (string.IsNullOrWhiteSpace(state))
            throw new InvalidCustomerException("State cannot be empty.");
        if (zipCode <= 0)
            throw new InvalidCustomerException("ZipCode must be a positive integer.");

        return new CustomerAddress
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            Type = type,
            Street = street.Trim(),
            Neighbourhood = neighbourhood.Trim(),
            State = state.Trim().ToUpperInvariant(),
            ZipCode = zipCode,
            IsDefault = isDefault,
            CreatedAt = createdAt ?? DateTime.UtcNow
        };
    }
}
