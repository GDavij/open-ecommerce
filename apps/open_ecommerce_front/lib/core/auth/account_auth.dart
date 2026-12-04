abstract interface class AccountAuth {
  bool get supported;
  Future<void> initialize();
  Future<void> signIn({Map<String, dynamic>? extraParameters});
  Future<String?> accessToken();
  Future<void> signOut();
  Future<void> forget();
  Stream<void> get sessionEnded;
}

abstract interface class CancellableAccountAuth implements AccountAuth {
  Future<void> cancelSignIn();
}

class AccountSessionExpired implements Exception {
  const AccountSessionExpired();
}
