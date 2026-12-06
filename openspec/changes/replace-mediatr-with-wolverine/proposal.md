## Why
MediatR v13+ is dual licensed (RPL-1.5 or paid commercial). The repo uses 12.2.0, which stays under its original permissive licence but is frozen. Wolverine is already adopted for messaging, so it can dispatch commands and queries in-process and remove a library and one dispatch model.

## What Changes
- Replace `IMediator`/`ISender` calls in controllers with Wolverine `IMessageBus.InvokeAsync`.
- Convert MediatR `IRequestHandler` classes (about 108 files reference MediatR: Stock 49, HumanResources 41, UserAccess 18) to Wolverine handlers, keeping handler contract interfaces (`I*CommandHandler`) where they exist.
- Preserve FluentValidation behaviour with a Wolverine middleware/policy so invalid commands are still rejected before handlers run.
- Remove `MediatR` packages.
- Out of scope: changing command/query shapes, response result objects or HTTP routes.

## Capabilities
### New Capabilities
- (none)

### Modified Capabilities
- `module-messaging`: in-process dispatch mechanism.

## Impact
Controllers and handlers in all three modules, validators registration, tests that reference MediatR. Depends on `replace-masstransit-with-wolverine`.
