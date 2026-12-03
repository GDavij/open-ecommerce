import 'package:flutter/material.dart';

import 'package:open_ecommerce_front/core/auth/permission_service.dart';
import 'package:open_ecommerce_front/core/models/saas_models.dart';
import 'package:open_ecommerce_front/domains/administration/data/administration_api.dart';

class TenantController extends ChangeNotifier {
  static final TenantController instance = TenantController._internal();
  TenantController._internal();

  final AdministrationApi _api = AdministrationApi();
  bool _initialized = false;
  List<TenantModel> _availableTenants = const [];
  TenantModel _currentTenant = _empty;

  TenantModel get currentTenant => _currentTenant;
  List<TenantModel> get availableTenants => _availableTenants;
  bool get isInitialized => _initialized;

  static final TenantModel _empty = TenantModel(
    id: '',
    name: 'No tenant',
    slug: '',
    planTier: 0,
    status: 0,
    customDomain: null,
    maxMonthlyShipments: 0,
    maxLogisticsHubs: 0,
    enable3dDigitalTwin: false,
    enableCustomWebhooks: false,
    createdAt: DateTime.utc(2026),
    contactEmail: '',
  );

  bool _listening = false;
  Future<void> init() async {
    if (!_listening) {
      _listening = true;
      UserSessionController.instance.addListener(_reloadForProfile);
    }
    await _reloadForProfile();
  }

  Future<void> _reloadForProfile() async {
    final revision = UserSessionController.instance.revision;
    _availableTenants = const [];
    _currentTenant = _empty;
    if (UserSessionController.instance.currentUser.activePermissions.isEmpty) {
      _initialized = true;
      notifyListeners();
      return;
    }
    try {
      final current = await _api.tenants.getCurrentTenant();

      final tenants =
          UserSessionController.instance.hasPermission(
            AppPermission.administrationManageTenants,
          )
          ? await _api.tenants.getTenants()
          : <TenantModel>[];
      if (revision != UserSessionController.instance.revision) return;
      _currentTenant = current ?? _empty;
      _availableTenants = tenants;
    } catch (_) {
      _currentTenant = _empty;
    }
    _initialized = true;
    notifyListeners();
  }

  Future<void> switchTenant(String tenantId) async {
    if (!UserSessionController.instance.hasPermission(
      AppPermission.administrationManageTenants,
    )) {
      return;
    }
    final updated = await _api.tenants.switchTenant(tenantId);
    if (updated != null) {
      _currentTenant = updated;

      notifyListeners();
    }
  }

  void updateCurrentTenantLocally(TenantModel updated) {
    _currentTenant = updated;
    final idx = _availableTenants.indexWhere((t) => t.id == updated.id);
    if (idx >= 0) {
      _availableTenants[idx] = updated;
    }
    notifyListeners();
  }
}
