using System;
using Core.Modules.Customers.Domain.Enums;

namespace Core.Modules.Customers.Domain.Contracts.Http.Commands.SetCustomerStatus;

public record SetCustomerStatusCommand(Guid CustomerId, CustomerStatus Status);
