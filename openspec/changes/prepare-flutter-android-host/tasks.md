# Tasks

- [x] Add the generated Android host without replacing existing application/platform code.
- [x] Add foreground location permissions and debug-only local networking; remove debug release signing.
- [x] Share a Flutter Android demo run configuration and document deferred SDK/device steps.
- [x] Validate configuration and run available Flutter checks plus all eleven backend suites.
- [x] Record evidence and commit this spec locally, leaving Android build/device testing pending.

## Verified result

- Android host generated from the installed Flutter 3.47.9 template; Flutter-generated metadata retains Linux/web migration entries. The Flutter analyzer added the Android platform-directory exclusion automatically. Existing Dart, Linux and web source files are unchanged.
- Nine XML files parse; foreground permission declarations, exact debug-only local network exceptions, shared demo arguments and removal of release debug signing pass source checks. Machine paths/generated plugin registration/Gradle wrappers remain ignored by the standard Flutter template.
- `flutter analyze lib` passes. All 101 Flutter tests pass in each default and explicit demo mode. All 365 backend tests pass across eleven projects using isolated verification databases and the in-memory broker.
- Sanitised receipt: `evidence/source-checks.json`. The shared run configuration is source-validated; Android Studio import/execution and Gradle/manifest merger are not tested yet.
- Read-only KVM diagnosis during setup confirms AMD SVM, loaded `kvm`/`kvm_amd`, accessible `/dev/kvm` and KVM API version 12. No KVM changes were needed. Android's own acceleration check awaits the emulator installation.
- Gabriel deferred SDK setup, licence acceptance, Android builds and emulator/physical-device GPS acceptance. Native normal account sign-in remains browser-only; the future first native check uses explicit local demo mode. Broader clean bootstrap/Franca simulation remains an unfinished proposal.
- Commit locally only. No remote push, service/data reset or live external provider call.
