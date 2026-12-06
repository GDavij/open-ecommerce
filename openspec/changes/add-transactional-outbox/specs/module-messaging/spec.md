## MODIFIED Requirements

### Requirement: Known coupling debt (as-is)
The system SHALL publish integration events through a transactional outbox so that publishing cannot diverge from database commits.

#### Scenario: Crash between save and publish
- **WHEN** the process stops after commit and before delivery
- **THEN** the event is delivered after restart
