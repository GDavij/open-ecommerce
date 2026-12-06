## ADDED Requirements

### Requirement: Linux adapter for the existing account journey

The Linux client SHALL run the existing account authorization flow through the default browser using S256 PKCE and the registered loopback callback. It SHALL grant workspace access only after session verification by the API.

#### Scenario: A browser returns to an active sign-in

- **WHEN** the identity provider returns the current authorization response to the registered IPv4 loopback callback
- **THEN** the client completes the exchange and requests the account's workspace from the API

#### Scenario: A cancelled sign-in is retried

- **WHEN** the user cancels and starts another sign-in
- **THEN** the client releases the previous listener and accepts only the callback associated with the current state

#### Scenario: The user signs out

- **WHEN** the user starts logout from a verified workspace
- **THEN** workspace access ends immediately and a new sign-in becomes available after logout and local credential cleanup finish
