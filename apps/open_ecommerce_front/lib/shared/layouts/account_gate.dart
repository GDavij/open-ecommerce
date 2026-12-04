import 'package:flutter/material.dart';

import '../../core/auth/account_session_controller.dart';

import 'package:open_ecommerce_front/domains/administration/application/tenant_controller.dart';

import 'responsive_shell.dart';

class AccountGate extends StatefulWidget {
  const AccountGate({super.key, this.controller});
  final AccountSessionController? controller;
  @override
  State<AccountGate> createState() => _AccountGateState();
}

class _AccountGateState extends State<AccountGate> with WidgetsBindingObserver {
  late final _session = widget.controller ?? AccountSessionController.instance;
  @override
  void initState() {
    super.initState();
    WidgetsBinding.instance.addObserver(this);
    _session.addListener(_changed);
    _session.initialize();
  }

  @override
  void didChangeAppLifecycleState(AppLifecycleState state) {
    if (state == AppLifecycleState.resumed &&
        !_session.canCancelSignIn &&
        _session.status == AccountSessionStatus.signingIn) {
      Future<void>.delayed(const Duration(milliseconds: 900), () {
        if (!mounted) return;
        if (_session.status == AccountSessionStatus.signingIn) {
          _session.cancelPendingSignIn();
        }
      });
    }
  }

  void _changed() {
    if (_session.hasWorkspace) {
      TenantController.instance.init();
    }
    if (mounted) setState(() {});
  }

  @override
  void dispose() {
    WidgetsBinding.instance.removeObserver(this);
    _session.removeListener(_changed);
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    if (_session.hasWorkspace) {
      return ResponsiveShell(key: ValueKey(_session.status));
    }
    final loading =
        _session.signingOut ||
        _session.status == AccountSessionStatus.initializing ||
        _session.status == AccountSessionStatus.signingIn;
    final unassigned = _session.status == AccountSessionStatus.noWorkspace;
    return Scaffold(
      body: Center(
        child: SingleChildScrollView(
          padding: const EdgeInsets.all(24),
          child: ConstrainedBox(
            constraints: const BoxConstraints(maxWidth: 460),
            child: Card(
              child: Padding(
                padding: const EdgeInsets.all(32),
                child: Column(
                  mainAxisSize: MainAxisSize.min,
                  crossAxisAlignment: CrossAxisAlignment.stretch,
                  children: [
                    const Icon(Icons.hub_outlined, size: 42),
                    const SizedBox(height: 20),
                    Text(
                      'Open Ecommerce',
                      style: Theme.of(context).textTheme.headlineMedium,
                      textAlign: TextAlign.center,
                    ),
                    const SizedBox(height: 12),
                    Text(
                      unassigned
                          ? 'No workspace assigned'
                          : 'Sign in to your workspace',
                      textAlign: TextAlign.center,
                      style: Theme.of(context).textTheme.titleLarge,
                    ),
                    const SizedBox(height: 12),
                    Text(
                      unassigned
                          ? 'Your account has no single assigned workspace. Ask your administrator to review your access.'
                          : 'Your account opens the tools assigned to your role.',
                      textAlign: TextAlign.center,
                    ),
                    if (_session.message != null)
                      Padding(
                        padding: const EdgeInsets.only(top: 16),
                        child: Text(
                          _session.message!,
                          textAlign: TextAlign.center,
                        ),
                      ),
                    const SizedBox(height: 24),
                    if (loading) ...[
                      const Center(child: CircularProgressIndicator()),
                      if (_session.canCancelSignIn &&
                          _session.status == AccountSessionStatus.signingIn)
                        TextButton(
                          onPressed: () => _session.cancelPendingSignIn(),
                          child: const Text('Cancel sign-in'),
                        ),
                    ] else if (unassigned)
                      FilledButton.icon(
                        onPressed: _session.signOut,
                        icon: const Icon(Icons.logout),
                        label: const Text('Sign out'),
                      )
                    else ...[
                      FilledButton.icon(
                        onPressed: _session.browserSupported
                            ? _session.signIn
                            : null,
                        icon: const Icon(Icons.login),
                        label: const Text('Sign in'),
                      ),
                      if (!_session.browserSupported)
                        const Padding(
                          padding: EdgeInsets.only(top: 12),
                          child: Text(
                            'Account sign-in is available in a browser.',
                            textAlign: TextAlign.center,
                          ),
                        ),
                      if (_session.demoEnabled) ...[
                        const SizedBox(height: 16),
                        OutlinedButton(
                          onPressed: _session.enterLocalDemo,
                          child: const Text('Open local demo'),
                        ),
                      ],
                    ],
                  ],
                ),
              ),
            ),
          ),
        ),
      ),
    );
  }
}
