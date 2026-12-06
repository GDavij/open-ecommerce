## 1. Local bootstrap

- [x] Add an isolated Podman lifecycle with loopback ports and runtime-only credentials.
- [x] Generate an identity overlay without editing the versioned realm.
- [x] Guard fresh Stock and Customers schema creation.
- [x] Validate clean boot, frontend targets and scoped shutdown; real sign-in remains pending.

## 2. Existing database migrations

- [ ] Inventory legacy Stock schema variants and migration history against backups or read-only copies, then reconcile the snapshot and test additive upgrades.
- [ ] Determine Customers deployment histories and design the initial migration and baseline adoption per supported state.
