import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/auth/permission_service.dart';

void main() {
  final session = UserSessionController.instance;
  tearDown(() {
    for (final p in UserSessionController.profiles) {
      p.resetToDefaults();
    }
    session.switchUser(UserProfile.administrator);
  });
  test('Every workspace has one distinct profile and all other workspaces are denied', () {
    final expected = <AppRole, String>{
      AppRole.administrator: 'administration',
      AppRole.executive: 'dashboard',
      AppRole.financeManager: 'finance',
      AppRole.logisticsLead: 'logistics',
      AppRole.courierDriver: 'courier',
      AppRole.warehouseManager: 'stock',
      AppRole.hrDirector: 'rh',
      AppRole.salesOperator: 'orders',
      AppRole.fiscalSpecialist: 'fiscal',
      AppRole.customer: 'storefront',
      AppRole.billingManager: 'saas',
      AppRole.developer: 'developer',
      AppRole.auditor: 'audit',
    };
    expect(UserSessionController.profiles.length, expected.length);
    expect(
      UserSessionController.profiles.map((p) => p.role).toSet(),
      expected.keys.toSet(),
    );
    for (final profile in UserSessionController.profiles) {
      session.switchUser(profile);
      for (final module in ProfilePermissions.modules.keys) {
        expect(
          session.canAccessModule(module),
          module == expected[profile.role],
          reason: '${profile.role}: $module',
        );
      }
      expect(session.currentUser.accessibleModuleLabels, [
        ProfilePermissions.labels[expected[profile.role]],
      ]);
      expect(session.canAccessModule('unknown-module'), isFalse);
    }
  });
  test('Administrator cannot acquire operational permissions by toggling or mutating its set', () {
    session.switchUser(UserProfile.administrator);
    for (final permission in AppPermission.values) {
      session.togglePermission(permission, true);
    }
    expect(
      session.currentUser.permissions,
      ProfilePermissions.ceilings[AppRole.administrator],
    );
    session.currentUser.activePermissions.add(AppPermission.storefrontRead);
    expect(session.canAccessModule('storefront'), isFalse);
    expect(
      session.hasPermission(AppPermission.shippingVerifyDelivery),
      isFalse,
    );
  });
  test('Revoking access fails closed without a dashboard fallback; reset stays within the role', () {
    session.switchUser(UserProfile.financeManager);
    session.togglePermission(AppPermission.financeRead, false);
    expect(session.canAccessModule('finance'), isFalse);
    expect(session.canAccessModule('dashboard'), isFalse);
    session.togglePermission(AppPermission.hrRead, true);
    expect(session.canAccessModule('rh'), isFalse);
    session.resetCurrentPermissions();
    expect(session.canAccessModule('finance'), isTrue);
  });
  test('Permission metadata covers each permission exactly once', () {
    expect(
      PermissionMetadata.all.map((p) => p.permission).toSet(),
      AppPermission.values.toSet(),
    );
    expect(PermissionMetadata.all.length, AppPermission.values.length);
  });
}
