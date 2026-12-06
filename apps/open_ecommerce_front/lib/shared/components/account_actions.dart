import 'package:flutter/material.dart';

import '../../core/auth/account_session_controller.dart';

class AccountActions extends StatelessWidget {
  const AccountActions({super.key, this.compact = false});
  final bool compact;
  @override
  Widget build(BuildContext context) => AnimatedBuilder(
    animation: AccountSessionController.instance,
    builder: (context, _) {
      final session = AccountSessionController.instance;
      final signedIn = session.isAccountSession;
      final label = signedIn ? 'Sign out' : 'Sign in with an account';
      final callback = signedIn ? session.signOut : session.signIn;
      if (compact) {
        return IconButton(
          tooltip: label,
          onPressed: callback,
          icon: Icon(signedIn ? Icons.logout : Icons.login),
        );
      }
      return Padding(
        padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 4),
        child: TextButton.icon(
          onPressed: callback,
          icon: Icon(signedIn ? Icons.logout : Icons.login),
          label: Text(label),
        ),
      );
    },
  );
}
