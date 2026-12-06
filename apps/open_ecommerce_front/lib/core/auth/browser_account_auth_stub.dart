import 'account_auth.dart';

AccountAuth createBrowserAccountAuth() => _UnsupportedAccountAuth();

class _UnsupportedAccountAuth implements AccountAuth {
  @override
  bool get supported => false;
  @override
  Future<void> initialize() async {}
  @override
  Future<void> signIn({Map<String, dynamic>? extraParameters}) async =>
      throw UnsupportedError('Browser sign-in is required.');
  @override
  Future<String?> accessToken() async => null;
  @override
  Future<void> signOut() async {}
  @override
  Future<void> forget() async {}
  @override
  Stream<void> get sessionEnded => const Stream.empty();
}
