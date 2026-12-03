import 'dart:async';

import 'package:open_ecommerce_front/core/auth/account_auth.dart';

class FakeAccountAuth implements AccountAuth {
  String? token;
  bool expired = false, failSignIn = false, failInitialize = false;
  int forgetCalls = 0, signOutCalls = 0;
  final ended = StreamController<void>.broadcast();
  @override
  bool get supported => true;
  @override
  Future<void> initialize() async {
    if (failInitialize) throw StateError("temporary provider error");
  }

  @override
  Future<void> signIn({Map<String, dynamic>? extraParameters}) async {
    if (failSignIn) throw StateError('private provider details');
  }

  @override
  Future<String?> accessToken() async {
    if (expired) throw const AccountSessionExpired();
    return token;
  }

  @override
  Future<void> signOut() async {
    signOutCalls++;
    token = null;
  }

  @override
  Future<void> forget() async {
    forgetCalls++;
    token = null;
  }

  @override
  Stream<void> get sessionEnded => ended.stream;
}

Map<String, dynamic> accountBody({
  String subject = 'signed-subject',
  List<String> roles = const ['Administrator'],
}) => {
  'subject': subject,
  'issuer': 'https://issuer.example/realm',
  'name': 'Synthetic Account',
  'email': 'account@example.invalid',
  'roles': roles,
};
