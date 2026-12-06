using System;
using System.Collections.Generic;
using Core.Modules.Customers.Domain.Enums;
using Core.Modules.Customers.Domain.Exceptions;

namespace Core.Modules.Customers.Domain.Entities;

internal class Customer
{
    public Guid Id { get; init; }
    public Guid UserId { get; private set; }
    public string Name { get; private set; } = default!;
    public string Email { get; private set; } = default!;
    public string? Phone { get; private set; }
    public CustomerSegment Segment { get; private set; } = CustomerSegment.Standard;
    public CustomerStatus Status { get; private set; } = CustomerStatus.Active;
    public decimal TotalSpend { get; private set; } = 0m;
    public int OrderCount { get; private set; } = 0;
    public DateTime CreatedAt { get; init; }
    public DateTime LastUpdate { get; private set; }

    public List<CustomerAddress> Addresses { get; private set; } = new();
    public List<CustomerInteraction> Interactions { get; private set; } = new();

    private Customer()
    {
    }

    public static Customer Create(
        Guid userId,
        string name,
        string email,
        string? phone = null,
        DateTime? createdAt = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidCustomerException("Customer name cannot be empty.");
        if (string.IsNullOrWhiteSpace(email))
            throw new InvalidCustomerException("Customer email cannot be empty.");

        var now = createdAt ?? DateTime.UtcNow;
        return new Customer
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = name.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            Phone = phone?.Trim(),
            Segment = CustomerSegment.Standard,
            Status = CustomerStatus.Active,
            TotalSpend = 0m,
            OrderCount = 0,
            CreatedAt = now,
            LastUpdate = now
        };
    }

    public void UpdateProfile(string name, string? phone)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidCustomerException("Customer name cannot be empty.");

        Name = name.Trim();
        Phone = phone?.Trim();
        LastUpdate = DateTime.UtcNow;
    }

    public void UpdateSegment(CustomerSegment segment)
    {
        Segment = segment;
        LastUpdate = DateTime.UtcNow;
    }

    public void UpdateStatus(CustomerStatus status)
    {
        Status = status;
        LastUpdate = DateTime.UtcNow;
    }

    public void RecordOrderSpend(decimal amount)
    {
        if (amount < 0)
            throw new InvalidCustomerException("Spend amount cannot be negative.");

        TotalSpend += amount;
        OrderCount++;

        if (TotalSpend >= 10000m && Segment == CustomerSegment.Standard)
        {
            Segment = CustomerSegment.VIP;
        }

        LastUpdate = DateTime.UtcNow;
    }
}
