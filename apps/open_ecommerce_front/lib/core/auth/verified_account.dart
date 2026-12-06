import 'permission_service.dart';

class VerifiedAccount {
  const VerifiedAccount({
    required this.subject,
    required this.issuer,
    required this.name,
    required this.email,
    required this.roles,
  });
  final String subject, issuer, name, email;
  final Set<String> roles;
  factory VerifiedAccount.fromJson(Map<String, dynamic> json) {
    final subject = json['subject'] as String? ?? '';
    final issuer = json['issuer'] as String? ?? '';
    if (subject.isEmpty || issuer.isEmpty) {
      throw const FormatException('Account identity is missing.');
    }
    return VerifiedAccount(
      subject: subject,
      issuer: issuer,
      name: json['name'] as String? ?? 'Signed-in account',
      email: json['email'] as String? ?? '',
      roles: (json['roles'] as List<dynamic>? ?? [])
          .whereType<String>()
          .toSet(),
    );
  }
  static const realmRoles = <String, AppRole>{
    'Administrator': AppRole.administrator,
    'Executive': AppRole.executive,
    'FinanceManager': AppRole.financeManager,
    'LogisticsManager': AppRole.logisticsLead,
    'Driver': AppRole.courierDriver,
    'StockManager': AppRole.warehouseManager,
    'HRManager': AppRole.hrDirector,
    'CustomerManager': AppRole.salesOperator,
    'FiscalManager': AppRole.fiscalSpecialist,
    'Customer': AppRole.customer,
    'BillingManager': AppRole.billingManager,
    'Developer': AppRole.developer,
    'Auditor': AppRole.auditor,
  };
  AppRole? get workspaceRole {
    if (roles.contains('Administrator')) return AppRole.administrator;
    final assigned = roles
        .map((role) => realmRoles[role])
        .whereType<AppRole>()
        .toSet();
    return assigned.length == 1 ? assigned.single : null;
  }

  UserProfile toProfile() {
    final role = workspaceRole;
    final template = role == null
        ? null
        : UserSessionController.availableProfiles.firstWhere(
            (p) => p.role == role,
          );
    final initials = name
        .trim()
        .split(RegExp(r'\s+'))
        .where((s) => s.isNotEmpty)
        .take(2)
        .map((s) => s[0])
        .join()
        .toUpperCase();
    return UserProfile(
      id: 'account:$issuer:$subject:${role?.name ?? 'unassigned'}',
      name: name,
      email: email,
      role: role ?? AppRole.customer,
      roleTitle: template?.roleTitle ?? 'No workspace assigned',
      avatarInitials: initials.isEmpty ? 'AC' : initials,
      avatarColor:
          template?.avatarColor ?? UserProfile.administrator.avatarColor,
      permissions: role == null ? {} : ProfilePermissions.ceilings[role]!,
    );
  }
}
