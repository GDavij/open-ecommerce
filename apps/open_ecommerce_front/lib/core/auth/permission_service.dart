import 'package:flutter/material.dart';

enum AppRole {
  administrator,
  executive,
  financeManager,
  logisticsLead,
  courierDriver,
  warehouseManager,
  hrDirector,
  salesOperator,
  fiscalSpecialist,
  customer,
  billingManager,
  developer,
  auditor,
}

enum AppPermission {
  // Orders
  ordersRead,
  ordersCreate,
  ordersCancel,
  ordersManage,

  // Stock & Inventory
  stockRead,
  stockRestockRequest,
  stockManage,

  // Finance & Procurement
  financeRead,
  financeAuthorizeRestock,
  financeSettleInvoice,
  financeManageBudgets,
  financeManageCashFlow,
  financeSettleTaxes,

  // Shipping & Fleet
  shippingRead,
  shippingDispatch,
  shippingTelemetryWrite,
  shippingVerifyDelivery,
  shippingManageRoutes,

  // Human Resources & Staff
  hrRead,
  hrManageStaff,
  hrManageContracts,
  hrManageShifts,
  hrManageRecruitment,

  // Invoicing & SEFAZ
  invoicingRead,
  invoicingIssue,
  invoicingOcrIntake,
  invoicingTaxSync,

  // Audit
  auditRead,
  administrationRead,
  administrationManageTenants,
  administrationManageAccess,
  dashboardRead,
  storefrontRead,
  storefrontCheckout,
  billingRead,
  billingManage,
  developerRead,
  developerManage,
}

class PermissionMetadata {
  final AppPermission permission;
  final String label;
  final String category;
  final String description;

  const PermissionMetadata({
    required this.permission,
    required this.label,
    required this.category,
    required this.description,
  });

  static const List<PermissionMetadata> all = [
    // Orders
    PermissionMetadata(
      permission: AppPermission.ordersRead,
      label: 'View Orders & Sagas',
      category: 'Commerce & Orders',
      description:
          'Search, inspect checkout sagas, customer details, and line items.',
    ),
    PermissionMetadata(
      permission: AppPermission.ordersCreate,
      label: 'Create Orders',
      category: 'Commerce & Orders',
      description: 'Place new e-commerce customer checkout orders.',
    ),
    PermissionMetadata(
      permission: AppPermission.ordersCancel,
      label: 'Cancel Orders & Trigger Compensations',
      category: 'Commerce & Orders',
      description: 'Trigger Wolverine compensating sagas to cancel orders and release inventory.',
    ),
    PermissionMetadata(
      permission: AppPermission.ordersManage,
      label: 'Manage Orders',
      category: 'Commerce & Orders',
      description: 'Full order management, refund authorizations, and VIP flag manipulation.',
    ),

    // Stock
    PermissionMetadata(
      permission: AppPermission.stockRead,
      label: 'View Inventory & Stock',
      category: 'Inventory & Stock',
      description: 'Check SKU availability, warehouse inventory, and procurement levels.',
    ),
    PermissionMetadata(
      permission: AppPermission.stockRestockRequest,
      label: 'Request Restock',
      category: 'Inventory & Stock',
      description:
          'Submit supplier restock procurement replenishment requests.',
    ),
    PermissionMetadata(
      permission: AppPermission.stockManage,
      label: 'Manage Stock Quantities',
      category: 'Inventory & Stock',
      description:
          'Directly adjust inventory physical counts and warehouse locations.',
    ),

    // Finance
    PermissionMetadata(
      permission: AppPermission.financeRead,
      label: 'View Finance & Treasury',
      category: 'Finance & Treasury',
      description: 'Access treasury dashboard, departmental budgets, and payment ledgers.',
    ),
    PermissionMetadata(
      permission: AppPermission.financeAuthorizeRestock,
      label: 'Authorize Procurement Clearance',
      category: 'Finance & Treasury',
      description: 'Approve or deny restock procurement expenditure requests.',
    ),
    PermissionMetadata(
      permission: AppPermission.financeSettleInvoice,
      label: 'Settle Vendor Accounts Payable',
      category: 'Finance & Treasury',
      description: 'Execute bank payments and tax retentions for supplier vendor invoices.',
    ),
    PermissionMetadata(
      permission: AppPermission.financeManageBudgets,
      label: 'Manage Departmental Budgets',
      category: 'Finance & Treasury',
      description:
          'Reallocate departmental budget caps and spend limits for 2026.',
    ),
    PermissionMetadata(
      permission: AppPermission.financeManageCashFlow,
      label: 'Manage Cash Flow & Treasury Projections',
      category: 'Finance & Treasury',
      description: 'Model 30-day inflows/outflows, operating cash runway, and liquidity reserves.',
    ),
    PermissionMetadata(
      permission: AppPermission.financeSettleTaxes,
      label: 'Settle Brazilian Tax Guides (DARF / GNRE)',
      category: 'Finance & Treasury',
      description:
          'Execute monthly settlement of interstate DIFAL and federal taxes.',
    ),

    // Shipping & Fleet
    PermissionMetadata(
      permission: AppPermission.shippingRead,
      label: 'View Logistics Fleet & Manifests',
      category: 'Shipping & Logistics',
      description: 'Inspect active delivery shipments, distribution hubs, and live radar maps.',
    ),
    PermissionMetadata(
      permission: AppPermission.shippingDispatch,
      label: 'Dispatch Manifests & Hub Batches',
      category: 'Shipping & Logistics',
      description: 'Authorize delivery manifests (romaneios) and dispatch courier routes.',
    ),
    PermissionMetadata(
      permission: AppPermission.shippingTelemetryWrite,
      label: 'Broadcast Driver GPS Telemetry',
      category: 'Shipping & Logistics',
      description: 'Stream live vehicle coordinates, speed, and heading over MQTT / REST.',
    ),
    PermissionMetadata(
      permission: AppPermission.shippingVerifyDelivery,
      label: 'Verify Delivery PIN Code',
      category: 'Shipping & Logistics',
      description: 'Enter the 6-digit customer PIN to physically confirm package handover.',
    ),
    PermissionMetadata(
      permission: AppPermission.shippingManageRoutes,
      label: 'Manage 3D Spatial Maps & Simulation',
      category: 'Shipping & Logistics',
      description: 'Simulate traffic corridors, dispatch dynamic stops, and manage 3D digital twin.',
    ),

    // Human Resources
    PermissionMetadata(
      permission: AppPermission.hrRead,
      label: 'View HR Collaborators & Operations',
      category: 'Human Resources',
      description: 'Browse staff directories, contracts, shifts, and recruitment pipelines.',
    ),
    PermissionMetadata(
      permission: AppPermission.hrManageStaff,
      label: 'Manage Staff Profiles',
      category: 'Human Resources',
      description:
          'Add or modify employee collaborator records and sector assignments.',
    ),
    PermissionMetadata(
      permission: AppPermission.hrManageContracts,
      label: 'Manage Payroll & Brazilian Labor Contracts',
      category: 'Human Resources',
      description: 'Calculate and settle monthly payroll, INSS, IRRF, and FGTS provisions.',
    ),
    PermissionMetadata(
      permission: AppPermission.hrManageShifts,
      label: 'Manage Driver Shifts & Rosters',
      category: 'Human Resources',
      description: 'Assign courier vehicle fleets, toggle on-duty status, and track CNH licenses.',
    ),
    PermissionMetadata(
      permission: AppPermission.hrManageRecruitment,
      label: 'Manage Recruitment Pipeline',
      category: 'Human Resources',
      description: 'Advance job applicants across hiring stages and evaluate resume scores.',
    ),

    // Invoicing & SEFAZ
    PermissionMetadata(
      permission: AppPermission.invoicingRead,
      label: 'View Fiscal Invoices & Tax Matrices',
      category: 'Fiscal & Invoicing (NF-e)',
      description: 'Inspect Brazilian NF-e invoices, 44-digit access keys, and tax rates.',
    ),
    PermissionMetadata(
      permission: AppPermission.invoicingIssue,
      label: 'Transmit NF-e to SEFAZ',
      category: 'Fiscal & Invoicing (NF-e)',
      description: 'Digitally sign and transmit electronic invoices for tax authority clearance.',
    ),
    PermissionMetadata(
      permission: AppPermission.invoicingOcrIntake,
      label: 'Execute AI Vision OCR Intake',
      category: 'Fiscal & Invoicing (NF-e)',
      description: 'Extract fiscal custody metadata from paper invoices using multimodal AI.',
    ),
    PermissionMetadata(
      permission: AppPermission.invoicingTaxSync,
      label: 'Synchronize Annual State Tax Rates',
      category: 'Fiscal & Invoicing (NF-e)',
      description: 'Fetch and update state ICMS, DIFAL, and FECP tax rate tables for 2026.',
    ),

    // Audit
    PermissionMetadata(
      permission: AppPermission.auditRead,
      label: 'View Security Audit Ledger',
      category: 'Audit & Compliance',
      description:
          'Inspect immutable append-only audit trail logs and security events.',
    ),
    PermissionMetadata(
      permission: AppPermission.administrationRead,
      label: 'View Administration',
      category: 'Administration',
      description: 'Review workspace administration and access roles.',
    ),
    PermissionMetadata(
      permission: AppPermission.administrationManageTenants,
      label: 'Manage Workspaces',
      category: 'Administration',
      description: 'Select and maintain the administrative workspace context.',
    ),
    PermissionMetadata(
      permission: AppPermission.administrationManageAccess,
      label: 'Inspect Access Roles',
      category: 'Administration',
      description:
          'Inspect the defined role boundaries and account administration.',
    ),
    PermissionMetadata(
      permission: AppPermission.dashboardRead,
      label: 'View Executive Dashboard',
      category: 'Executive Overview',
      description: 'Read fleet and fiscal overview metrics without operating business workflows.',
    ),
    PermissionMetadata(
      permission: AppPermission.storefrontRead,
      label: 'Browse Storefront',
      category: 'Customer Storefront',
      description: 'Browse products and delivery quotes as a customer.',
    ),
    PermissionMetadata(
      permission: AppPermission.storefrontCheckout,
      label: 'Customer Checkout',
      category: 'Customer Storefront',
      description: 'Place and track purchases for the signed-in customer.',
    ),
    PermissionMetadata(
      permission: AppPermission.billingRead,
      label: 'View Plans and Quotas',
      category: 'Billing',
      description: 'Review subscription plans and usage.',
    ),
    PermissionMetadata(
      permission: AppPermission.billingManage,
      label: 'Manage Subscription',
      category: 'Billing',
      description: 'Manage the local subscription plan.',
    ),
    PermissionMetadata(
      permission: AppPermission.developerRead,
      label: 'View Integrations',
      category: 'Developer Integrations',
      description: 'Review API keys, webhooks and delivery logs.',
    ),
    PermissionMetadata(
      permission: AppPermission.developerManage,
      label: 'Manage Integrations',
      category: 'Developer Integrations',
      description: 'Manage API keys and webhook integrations.',
    ),
  ];
}

class ProfilePermissions {
  static const Map<AppRole, Set<AppPermission>> ceilings = {
    AppRole.administrator: {
      AppPermission.administrationRead,
      AppPermission.administrationManageTenants,
      AppPermission.administrationManageAccess,
    },
    AppRole.executive: {AppPermission.dashboardRead},
    AppRole.financeManager: {
      AppPermission.financeRead,
      AppPermission.financeAuthorizeRestock,
      AppPermission.financeSettleInvoice,
      AppPermission.financeManageBudgets,
      AppPermission.financeManageCashFlow,
      AppPermission.financeSettleTaxes,
    },
    AppRole.logisticsLead: {
      AppPermission.shippingRead,
      AppPermission.shippingDispatch,
      AppPermission.shippingVerifyDelivery,
      AppPermission.shippingManageRoutes,
      AppPermission.hrManageShifts,
    },
    AppRole.courierDriver: {
      AppPermission.shippingTelemetryWrite,
      AppPermission.shippingVerifyDelivery,
    },
    AppRole.warehouseManager: {
      AppPermission.stockRead,
      AppPermission.stockRestockRequest,
      AppPermission.stockManage,
    },
    AppRole.hrDirector: {
      AppPermission.hrRead,
      AppPermission.hrManageStaff,
      AppPermission.hrManageContracts,
      AppPermission.hrManageShifts,
      AppPermission.hrManageRecruitment,
    },
    AppRole.salesOperator: {
      AppPermission.ordersRead,
      AppPermission.ordersCreate,
      AppPermission.ordersCancel,
      AppPermission.ordersManage,
    },
    AppRole.fiscalSpecialist: {
      AppPermission.invoicingRead,
      AppPermission.invoicingIssue,
      AppPermission.invoicingOcrIntake,
      AppPermission.invoicingTaxSync,
    },
    AppRole.customer: {
      AppPermission.storefrontRead,
      AppPermission.storefrontCheckout,
    },
    AppRole.billingManager: {
      AppPermission.billingRead,
      AppPermission.billingManage,
    },
    AppRole.developer: {
      AppPermission.developerRead,
      AppPermission.developerManage,
    },
    AppRole.auditor: {AppPermission.auditRead},
  };
  static const Map<String, AppPermission> modules = {
    'administration': AppPermission.administrationRead,
    'dashboard': AppPermission.dashboardRead,
    'orders': AppPermission.ordersRead,
    'logistics': AppPermission.shippingRead,
    'stock': AppPermission.stockRead,
    'finance': AppPermission.financeRead,
    'rh': AppPermission.hrRead,
    'fiscal': AppPermission.invoicingRead,
    'courier': AppPermission.shippingTelemetryWrite,
    'storefront': AppPermission.storefrontRead,
    'saas': AppPermission.billingRead,
    'developer': AppPermission.developerRead,
    'audit': AppPermission.auditRead,
  };
  static const Map<String, String> labels = {
    'administration': 'Administration',
    'dashboard': 'Dashboard',
    'orders': 'Orders & Saga',
    'logistics': 'Logistics Fleet',
    'stock': 'Inventory & Stock',
    'finance': 'Finance & Treasury',
    'rh': 'Human Resources',
    'fiscal': 'Fiscal & NF-e',
    'courier': 'Courier Cockpit',
    'storefront': 'B2C Storefront',
    'saas': 'SaaS Plans & Quotas',
    'developer': 'Developer Console',
    'audit': 'Audit Ledger',
  };
}

class UserProfile {
  final String id, name, email, roleTitle, avatarInitials;
  final AppRole role;
  final Color avatarColor;
  final Set<AppPermission> defaultPermissions;
  final Set<AppPermission> activePermissions;

  UserProfile({
    required this.id,
    required this.name,
    required this.email,
    required this.role,
    required this.roleTitle,
    required this.avatarInitials,
    required this.avatarColor,
    required Set<AppPermission> permissions,
  }) : defaultPermissions = Set.unmodifiable(
         permissions.intersection(ProfilePermissions.ceilings[role] ?? {}),
       ),
       activePermissions = Set.from(
         permissions.intersection(ProfilePermissions.ceilings[role] ?? {}),
       );

  String get identityUsername => 'profile-${role.name.toLowerCase()}';
  Set<AppPermission> get permissions => Set.unmodifiable(activePermissions);
  bool hasPermission(AppPermission permission) =>
      (ProfilePermissions.ceilings[role]?.contains(permission) ?? false) &&
      activePermissions.contains(permission);
  bool hasAnyPermission(List<AppPermission> permissions) =>
      permissions.any(hasPermission);
  void togglePermission(AppPermission permission, bool enabled) {
    if (enabled &&
        (ProfilePermissions.ceilings[role]?.contains(permission) ?? false)) {
      activePermissions.add(permission);
    } else {
      activePermissions.remove(permission);
    }
  }

  void resetToDefaults() {
    activePermissions
      ..clear()
      ..addAll(defaultPermissions);
  }

  List<String> get accessibleModuleLabels => ProfilePermissions.modules.entries
      .where((entry) => hasPermission(entry.value))
      .map((entry) => ProfilePermissions.labels[entry.key]!)
      .toList();
  static UserProfile get administrator => UserSessionController
      .availableProfiles
      .firstWhere((p) => p.role == AppRole.administrator);
  static UserProfile get courierDriver => UserSessionController
      .availableProfiles
      .firstWhere((p) => p.role == AppRole.courierDriver);
  static UserProfile get logisticsLead => UserSessionController
      .availableProfiles
      .firstWhere((p) => p.role == AppRole.logisticsLead);
  static UserProfile get financeManager => UserSessionController
      .availableProfiles
      .firstWhere((p) => p.role == AppRole.financeManager);
}

class UserSessionController extends ChangeNotifier {
  static final UserSessionController instance = UserSessionController._();
  UserSessionController._();
  static List<UserProfile> get profiles => List.unmodifiable(availableProfiles);
  static final List<UserProfile> availableProfiles = [
    UserProfile(
      id: 'workspace-administrator',
      name: 'Gabriel Medina',
      email: 'gabriel.medina@openecommerce.io',
      role: AppRole.administrator,
      roleTitle: 'System Administrator',
      avatarInitials: 'GM',
      avatarColor: const Color(0xFF6366F1),
      permissions: ProfilePermissions.ceilings[AppRole.administrator]!,
    ),
    UserProfile(
      id: 'workspace-executive',
      name: 'Executive Viewer',
      email: 'executive@openecommerce.local',
      role: AppRole.executive,
      roleTitle: 'Executive Overview',
      avatarInitials: 'EV',
      avatarColor: const Color(0xFF64748B),
      permissions: ProfilePermissions.ceilings[AppRole.executive]!,
    ),
    UserProfile(
      id: 'workspace-financeManager',
      name: 'Elena Rostova',
      email: 'elena.rostova@openecommerce.io',
      role: AppRole.financeManager,
      roleTitle: 'Finance & Procurement',
      avatarInitials: 'ER',
      avatarColor: const Color(0xFF10B981),
      permissions: ProfilePermissions.ceilings[AppRole.financeManager]!,
    ),
    UserProfile(
      id: 'workspace-logisticsLead',
      name: 'Lucas Silva',
      email: 'lucas.silva@openecommerce.io',
      role: AppRole.logisticsLead,
      roleTitle: 'Logistics Fleet Coordinator',
      avatarInitials: 'LS',
      avatarColor: const Color(0xFF3B82F6),
      permissions: ProfilePermissions.ceilings[AppRole.logisticsLead]!,
    ),
    UserProfile(
      id: 'workspace-courierDriver',
      name: 'Carlos Lima',
      email: 'carlos.lima@openecommerce.io',
      role: AppRole.courierDriver,
      roleTitle: 'Field Courier & Driver',
      avatarInitials: 'CL',
      avatarColor: const Color(0xFFF59E0B),
      permissions: ProfilePermissions.ceilings[AppRole.courierDriver]!,
    ),
    UserProfile(
      id: 'workspace-warehouseManager',
      name: 'Roberto Souza',
      email: 'roberto.souza@openecommerce.io',
      role: AppRole.warehouseManager,
      roleTitle: 'Warehouse & Inventory',
      avatarInitials: 'RS',
      avatarColor: const Color(0xFF8B5CF6),
      permissions: ProfilePermissions.ceilings[AppRole.warehouseManager]!,
    ),
    UserProfile(
      id: 'workspace-hrDirector',
      name: 'Helena Soares',
      email: 'helena.soares@openecommerce.io',
      role: AppRole.hrDirector,
      roleTitle: 'People & Operations',
      avatarInitials: 'HS',
      avatarColor: const Color(0xFFEC4899),
      permissions: ProfilePermissions.ceilings[AppRole.hrDirector]!,
    ),
    UserProfile(
      id: 'workspace-salesOperator',
      name: 'Beatriz Ramos',
      email: 'beatriz.ramos@openecommerce.io',
      role: AppRole.salesOperator,
      roleTitle: 'Sales & Customer Operations',
      avatarInitials: 'BR',
      avatarColor: const Color(0xFF06B6D4),
      permissions: ProfilePermissions.ceilings[AppRole.salesOperator]!,
    ),
    UserProfile(
      id: 'workspace-fiscalSpecialist',
      name: 'Fiscal Specialist',
      email: 'fiscal@openecommerce.local',
      role: AppRole.fiscalSpecialist,
      roleTitle: 'Fiscal & Invoicing',
      avatarInitials: 'FS',
      avatarColor: const Color(0xFFEAB308),
      permissions: ProfilePermissions.ceilings[AppRole.fiscalSpecialist]!,
    ),
    UserProfile(
      id: 'workspace-customer',
      name: 'Storefront Customer',
      email: 'customer@openecommerce.local',
      role: AppRole.customer,
      roleTitle: 'Customer Storefront',
      avatarInitials: 'SC',
      avatarColor: const Color(0xFF14B8A6),
      permissions: ProfilePermissions.ceilings[AppRole.customer]!,
    ),
    UserProfile(
      id: 'workspace-billingManager',
      name: 'Billing Manager',
      email: 'billing@openecommerce.local',
      role: AppRole.billingManager,
      roleTitle: 'Plans & Subscriptions',
      avatarInitials: 'BM',
      avatarColor: const Color(0xFFD946EF),
      permissions: ProfilePermissions.ceilings[AppRole.billingManager]!,
    ),
    UserProfile(
      id: 'workspace-developer',
      name: 'Integration Developer',
      email: 'developer@openecommerce.local',
      role: AppRole.developer,
      roleTitle: 'Developer Integrations',
      avatarInitials: 'ID',
      avatarColor: const Color(0xFF6366F1),
      permissions: ProfilePermissions.ceilings[AppRole.developer]!,
    ),
    UserProfile(
      id: 'workspace-auditor',
      name: 'Audit Reviewer',
      email: 'audit@openecommerce.local',
      role: AppRole.auditor,
      roleTitle: 'Audit & Compliance',
      avatarInitials: 'AR',
      avatarColor: const Color(0xFF78716C),
      permissions: ProfilePermissions.ceilings[AppRole.auditor]!,
    ),
  ];
  late UserProfile _currentUser = availableProfiles.first;
  bool _accountActive = false;
  bool get accountActive => _accountActive;
  bool get canSwitchDemoProfiles => const bool.fromEnvironment('OPEN_ECOMMERCE_DEMO_PROFILES') && !_accountActive;
  void activateAccount(UserProfile profile) {
    _accountActive = true;
    if (_currentUser.id == profile.id && _currentUser.name == profile.name && _currentUser.email == profile.email) return;
    _currentUser = profile; _revision++; notifyListeners();
  }
  void clearAccount() {
    _accountActive = false;
    _currentUser = UserProfile(id:'signed-out', name:'Signed out', email:'', role:AppRole.customer,
      roleTitle:'No active session', avatarInitials:'AC', avatarColor:const Color(0xFF64748B), permissions:{});
    _revision++; notifyListeners();
  }
  void startLocalDemo() { _accountActive = false; switchUser(availableProfiles.first); }
  int _revision = 0;
  UserProfile get currentUser => _currentUser;
  int get revision => _revision;
  void switchUser(UserProfile profile) {
    if (_accountActive) return;
    if (_currentUser.id != profile.id) {
      _currentUser = profile;
      _revision++;
      notifyListeners();
    }
  }

  void togglePermission(AppPermission permission, bool enabled) {
    if (_accountActive) return;
    _currentUser.togglePermission(permission, enabled);
    notifyListeners();
  }

  void resetCurrentPermissions() {
    if (_accountActive) return;
    _currentUser.resetToDefaults();
    notifyListeners();
  }

  bool hasPermission(AppPermission permission) =>
      _currentUser.hasPermission(permission);
  bool hasAnyPermission(List<AppPermission> permissions) =>
      _currentUser.hasAnyPermission(permissions);
  bool canAccessModule(String moduleId) {
    final permission = ProfilePermissions.modules[moduleId];
    return permission != null && hasPermission(permission);
  }
}
