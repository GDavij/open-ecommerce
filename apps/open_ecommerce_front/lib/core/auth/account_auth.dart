abstract interface class AccountAuth {
  bool get supported;
  Future<void> initialize();
  Future<void> signIn({Map<String, dynamic>? extraParameters});
  Future<String?> accessToken();
  Future<void> signOut();
  Future<void> forget();
  Stream<void> get sessionEnded;
}

class AccountSessionExpired implements Exception {
  const AccountSessionExpired();
}
