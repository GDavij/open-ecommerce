import '../components/account_actions.dart';
import '../../features/administration/presentation/administration_screen.dart';
import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import '../../core/auth/permission_service.dart';
import 'package:open_ecommerce_front/domains/administration/data/administration_api.dart';
import '../../core/theme/app_colors.dart';
import '../../core/theme/app_layout.dart';
import '../../core/theme/app_theme.dart';
import '../../core/theme/app_typography.dart';
import '../../features/audit/presentation/audit_ledger_screen.dart';
import '../../features/courier/presentation/courier_mobile_screen.dart';
import '../../features/dashboard/presentation/dashboard_screen.dart';
import '../../features/developer/presentation/developer_portal_screen.dart';
import '../../features/finance/presentation/finance_hub_screen.dart';
import '../../features/fiscal/presentation/invoices_screen.dart';
import '../../features/logistics/presentation/shipments_screen.dart';
import '../../features/orders/presentation/orders_screen.dart';
import '../../features/rh/presentation/rh_screen.dart';
import '../../features/saas/presentation/subscription_plans_screen.dart';
import '../../features/stock/presentation/inventory_screen.dart';
import '../../features/storefront/presentation/storefront_screen.dart';
import '../components/bespoke_sidebar.dart';
import '../components/user_login_permissions_dialog.dart';

class AppModuleSpec {
  final String id;
  final String label;
  final String shortLabel;
  final IconData icon;
  final String? badge;

  const AppModuleSpec({
    required this.id,
    required this.label,
    required this.shortLabel,
    required this.icon,
    this.badge,
  });
}

class ResponsiveShell extends StatefulWidget {
  const ResponsiveShell({super.key});

  @override
  State<ResponsiveShell> createState() => _ResponsiveShellState();
}

class _ResponsiveShellState extends State<ResponsiveShell> {
  String _selectedProfile = UserSessionController.instance.currentUser.id;
  int _currentIndex = 0;

  static const List<AppModuleSpec> _allModules = [
    AppModuleSpec(id: 'administration', label: 'Administration', shortLabel: 'Admin', icon: Icons.admin_panel_settings_outlined, badge: 'Admin'),
    AppModuleSpec(
      id: 'dashboard',
      label: 'Dashboard',
      shortLabel: 'Dashboard',
      icon: Icons.dashboard_outlined,
    ),
    AppModuleSpec(
      id: 'orders',
      label: 'Orders & Saga',
      shortLabel: 'Orders',
      icon: Icons.shopping_bag_outlined,
      badge: 'Saga',
    ),
    AppModuleSpec(
      id: 'logistics',
      label: 'Logistics Fleet',
      shortLabel: 'Fleet',
      icon: Icons.local_shipping_outlined,
      badge: 'Live',
    ),
    AppModuleSpec(
      id: 'stock',
      label: 'Inventory & Stock',
      shortLabel: 'Stock',
      icon: Icons.inventory_2_outlined,
      badge: 'Stock',
    ),
    AppModuleSpec(
      id: 'finance',
      label: 'Finance & Treasury',
      shortLabel: 'Finance',
      icon: Icons.account_balance_outlined,
    ),
    AppModuleSpec(
      id: 'rh',
      label: 'Human Resources',
      shortLabel: 'RH',
      icon: Icons.people_alt_outlined,
      badge: 'RH',
    ),
    AppModuleSpec(
      id: 'fiscal',
      label: 'Fiscal & NF-e',
      shortLabel: 'Fiscal',
      icon: Icons.receipt_long_outlined,
    ),
    AppModuleSpec(
      id: 'courier',
      label: 'Courier Cockpit',
      shortLabel: 'Courier',
      icon: Icons.two_wheeler_outlined,
      badge: 'Driver',
    ),
    AppModuleSpec(
      id: 'storefront',
      label: 'B2C Storefront',
      shortLabel: 'Store',
      icon: Icons.storefront_outlined,
      badge: 'Store',
    ),
    AppModuleSpec(
      id: 'saas',
      label: 'SaaS Plans & Quotas',
      shortLabel: 'SaaS',
      icon: Icons.workspace_premium_outlined,
      badge: 'SaaS',
    ),
    AppModuleSpec(
      id: 'developer',
      label: 'Developer Console',
      shortLabel: 'Dev',
      icon: Icons.terminal_outlined,
      badge: 'Dev',
    ),
    AppModuleSpec(
      id: 'audit',
      label: 'Audit Ledger',
      shortLabel: 'Audit',
      icon: Icons.fact_check_outlined,
      badge: 'Ledger',
    ),
  ];

  @override
  void initState() {
    super.initState();
    ThemeController.mode.addListener(_onSessionOrThemeChanged);
    UserSessionController.instance.addListener(_onSessionOrThemeChanged);
  }

  @override
  void dispose() {
    ThemeController.mode.removeListener(_onSessionOrThemeChanged);
    UserSessionController.instance.removeListener(_onSessionOrThemeChanged);
    super.dispose();
  }

  void _onSessionOrThemeChanged() {
    if (mounted) {
      setState(() {
        final profile = UserSessionController.instance.currentUser.id;
        if (_selectedProfile != profile) { _selectedProfile = profile; _currentIndex = 0; }
        final authorized = _getAuthorizedModules();
        if (_currentIndex >= authorized.length) {
          _currentIndex = 0;
        }
      });
    }
  }

  List<AppModuleSpec> _getAuthorizedModules() {
    final list = _allModules
        .where((m) => UserSessionController.instance.canAccessModule(m.id))
        .toList();
    return list;
  }

  void _onNavigateToModule(String moduleId) {
    final authorized = _getAuthorizedModules();
    final index = authorized.indexWhere((m) => m.id == moduleId);
    if (index >= 0) {
      setState(() => _currentIndex = index);
    } else {
      final user = UserSessionController.instance.currentUser;
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          content: Text(
            'Access Restricted: Your profile (${user.name}) does not have permission to view that module.',
          ),
          backgroundColor: AppColors.error,
          duration: const Duration(seconds: 3),
        ),
      );
    }
  }

  void _onLegacyNavigate(int targetIndex) {
    // Map legacy integer targets:
    // 0: dashboard, 1: orders, 2: logistics, 3: courier or finance, 5: fiscal
    if (targetIndex == 3) {
      _onNavigateToModule('courier');
    } else if (targetIndex == 2) {
      _onNavigateToModule('logistics');
    } else if (targetIndex == 5) {
      _onNavigateToModule('fiscal');
    } else {
      final authorized = _getAuthorizedModules();
      if (targetIndex >= 0 && targetIndex < authorized.length) {
        setState(() => _currentIndex = targetIndex);
      }
    }
  }

  Widget _buildScreenForModule(String moduleId, bool isDark) {
    switch (moduleId) {
      case 'administration':
        return const AdministrationScreen();
      case 'dashboard':
        return DashboardScreen(
          key: ValueKey('dash_$isDark'),
          onNavigate: _onLegacyNavigate,
          onNavigateToModule: _onNavigateToModule,
        );
      case 'orders':
        return OrdersScreen(
          key: ValueKey('orders_$isDark'),
        );
      case 'logistics':
        return ShipmentsScreen(key: ValueKey('shipments_$isDark'));
      case 'stock':
        return InventoryScreen(key: ValueKey('stock_$isDark'));
      case 'finance':
        return FinanceHubScreen(key: ValueKey('finance_$isDark'));
      case 'rh':
        return RhScreen(key: ValueKey('rh_$isDark'));
      case 'fiscal':
        return InvoicesScreen(key: ValueKey('invoices_$isDark'));
      case 'courier':
        return CourierMobileScreen(key: ValueKey('courier_$isDark'));
      case 'storefront':
        return StorefrontScreen(
          key: ValueKey('storefront_$isDark'),
        );
      case 'saas':
        return SubscriptionPlansScreen(key: ValueKey('saas_$isDark'));
      case 'developer':
        return DeveloperPortalScreen(key: ValueKey('developer_$isDark'));
      case 'audit':
        return AuditLedgerScreen(key: ValueKey('audit_$isDark'));
      default:
        return const SizedBox.shrink();
    }
  }

  @override
  Widget build(BuildContext context) {
    final isDesktop = MediaQuery.of(context).size.width >= 900;
    final isDark = ThemeController.isDark;
    final currentUser = UserSessionController.instance.currentUser;
    final authorizedModules = _getAuthorizedModules();

    if (_currentIndex >= authorizedModules.length) {
      _currentIndex = 0;
    }

    if (authorizedModules.isEmpty) {
      return Scaffold(
        body: Center(
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              const Text('No workspace access is available for this profile.'),
              TextButton(
                onPressed: () => showDialog(
                  context: context,
                  builder: (_) => const UserLoginPermissionsDialog(),
                ),
                child: const Text('Choose a workspace profile'),
              ),
            ],
          ),
        ),
      );
    }

    final activeModule = authorizedModules[_currentIndex];
    final navItems = authorizedModules
        .map((m) => NavItem(label: m.label, icon: m.icon, badge: m.badge))
        .toList();

    return Scaffold(
      backgroundColor: AppColors.voidBackground,
      appBar: isDesktop
          ? null
          : AppBar(
              backgroundColor: AppColors.surface,
              elevation: 0,
              titleSpacing: 16,
              actions: [
                const AccountActions(compact: true),
                // Mobile User Profile & Permission Switcher Pill
                InkWell(
                  onTap: () {
                    showDialog(
                      context: context,
                      builder: (_) => const UserLoginPermissionsDialog(),
                    );
                  },
                  borderRadius: BorderRadius.circular(16),
                  child: Container(
                    margin: const EdgeInsets.symmetric(vertical: 8, horizontal: 2),
                    padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 4),
                    decoration: BoxDecoration(
                      color: AppColors.surfaceElevated,
                      borderRadius: BorderRadius.circular(16),
                      border: Border.all(color: AppColors.border),
                    ),
                    child: Row(
                      mainAxisSize: MainAxisSize.min,
                      children: [
                        CircleAvatar(
                          radius: 10,
                          backgroundColor: currentUser.avatarColor,
                          child: Text(
                            currentUser.avatarInitials,
                            style: const TextStyle(
                              fontSize: 9,
                              color: Colors.white,
                              fontWeight: FontWeight.bold,
                            ),
                          ),
                        ),
                        const SizedBox(width: 4),
                        Icon(Icons.arrow_drop_down, size: 16, color: AppColors.textMuted),
                      ],
                    ),
                  ),
                ),
                if (UserSessionController.instance.hasPermission(AppPermission.administrationManageTenants))
                PopupMenuButton<String>(
                  tooltip: 'Database & Seeding Controls',
                  icon: const Icon(Icons.storage_outlined, color: AppColors.primary),
                  onSelected: (val) async {
                    final api = AdministrationApi();
                    if (val == 'seed') {
                      final ok = await api.database.seedEnterpriseData();
                      if (context.mounted) {
                        ScaffoldMessenger.of(context).showSnackBar(
                          SnackBar(
                            content: Text(ok ? 'Enterprise data seeded successfully into PostgreSQL!' : 'Failed to seed data.'),
                            backgroundColor: ok ? AppColors.success : AppColors.error,
                          ),
                        );
                        setState(() {});
                      }
                    } else if (val == 'reset') {
                      final ok = await api.database.resetDatabase();
                      if (context.mounted) {
                        ScaffoldMessenger.of(context).showSnackBar(
                          SnackBar(
                            content: Text(ok ? 'Database reset to clean empty state!' : 'Failed to reset database.'),
                            backgroundColor: ok ? AppColors.success : AppColors.error,
                          ),
                        );
                        setState(() {});
                      }
                    } else if (val == 'status') {
                      final status = await api.database.getDatabaseStatus();
                      if (context.mounted) {
                        showDialog(
                          context: context,
                          builder: (ctx) => AlertDialog(
                            backgroundColor: AppColors.surface,
                            title: const Row(
                              children: [
                                Icon(Icons.storage, color: AppColors.primary),
                                SizedBox(width: 8),
                                Text('Database Status'),
                              ],
                            ),
                            content: Column(
                              mainAxisSize: MainAxisSize.min,
                              crossAxisAlignment: CrossAxisAlignment.start,
                              children: [
                                Text('Empty State: ${status?['isEmpty'] ?? 'Unknown'}', style: AppTypography.bodyMedium),
                                const SizedBox(height: 6),
                                Text('Shipments: ${status?['shipments'] ?? 0}', style: AppTypography.bodyMedium),
                                Text('Logistics Hubs: ${status?['logisticsHubs'] ?? 0}', style: AppTypography.bodyMedium),
                                Text('Delivery Manifests: ${status?['deliveryManifests'] ?? 0}', style: AppTypography.bodyMedium),
                                Text('Fiscal Invoices: ${status?['invoices'] ?? 0}', style: AppTypography.bodyMedium),
                                Text('Customer Orders: ${status?['orders'] ?? 0}', style: AppTypography.bodyMedium),
                              ],
                            ),
                            actions: [
                              TextButton(
                                onPressed: () => Navigator.of(ctx).pop(),
                                child: const Text('Close'),
                              ),
                            ],
                          ),
                        );
                      }
                    }
                  },
                  itemBuilder: (ctx) => [
                    PopupMenuItem(
                      value: 'seed',
                      child: Row(
                        children: [
                          Icon(Icons.dataset_linked, size: 18, color: AppColors.primary),
                          const SizedBox(width: 8),
                          const Text('Seed Enterprise Data'),
                        ],
                      ),
                    ),
                    PopupMenuItem(
                      value: 'reset',
                      child: Row(
                        children: [
                          Icon(Icons.delete_sweep_outlined, size: 18, color: AppColors.error),
                          const SizedBox(width: 8),
                          const Text('Reset Database (Empty State)'),
                        ],
                      ),
                    ),
                    PopupMenuItem(
                      value: 'status',
                      child: Row(
                        children: [
                          Icon(Icons.info_outline, size: 18, color: AppColors.textSecondary),
                          const SizedBox(width: 8),
                          const Text('Inspect Database Status'),
                        ],
                      ),
                    ),
                  ],
                ),
                IconButton(
                  tooltip: isDark ? 'Switch to Light Theme' : 'Switch to Dark Theme',
                  icon: Icon(
                    isDark ? Icons.light_mode_outlined : Icons.dark_mode_outlined,
                    color: AppColors.textSecondary,
                  ),
                  onPressed: () {
                    ThemeController.toggleTheme();
                  },
                ),
              ],
              title: Row(
                mainAxisSize: MainAxisSize.min,
                children: [
                  Container(
                    width: 24,
                    height: 24,
                    decoration: BoxDecoration(
                      color: AppColors.primary,
                      borderRadius: BorderRadius.circular(6),
                    ),
                    child: const Icon(Icons.hub_outlined, color: Colors.white, size: 14),
                  ),
                  const SizedBox(width: 8),
                  Flexible(
                    child: Text(
                      'Open Ecommerce',
                      style: AppTypography.h3.copyWith(fontSize: 14),
                      overflow: TextOverflow.ellipsis,
                    ),
                  ),
                ],
              ),
              bottom: PreferredSize(
                preferredSize: const Size.fromHeight(1),
                child: Container(color: AppColors.border, height: 1),
              ),
            ),
      body: CallbackShortcuts(
        bindings: {
          const SingleActivator(LogicalKeyboardKey.arrowLeft, alt: true): () {
            if (_currentIndex > 0) setState(() => _currentIndex--);
          },
          const SingleActivator(LogicalKeyboardKey.arrowRight, alt: true): () {
            if (_currentIndex < authorizedModules.length - 1) {
              setState(() => _currentIndex++);
            }
          },
        },
        child: isDesktop
            ? Row(
                children: [
                  BespokeSidebar(
                    selectedIndex: _currentIndex,
                    onItemSelected: (idx) => setState(() => _currentIndex = idx),
                    items: navItems,
                  ),
                  Expanded(
                    child: _buildAnimatedModuleBody(context, activeModule.id, isDark),
                  ),
                ],
              )
            : SafeArea(
                top: false,
                child: _buildAnimatedModuleBody(context, activeModule.id, isDark),
              ),
      ),
      bottomNavigationBar: isDesktop || authorizedModules.length <= 1
          ? null
          : _buildMobileBottomBar(context, authorizedModules),
    );
  }

  Widget _buildAnimatedModuleBody(
    BuildContext context,
    String moduleId,
    bool isDark,
  ) {
    final duration = AppLayout.effectiveDuration(context, AppLayout.motionStandard);
    return AnimatedSwitcher(
      duration: duration,
      switchInCurve: AppLayout.motionCurve,
      switchOutCurve: AppLayout.motionCurve,
      transitionBuilder: (child, animation) {
        final slide = Tween<Offset>(
          begin: const Offset(0.015, 0),
          end: Offset.zero,
        ).animate(animation);
        return FadeTransition(
          opacity: animation,
          child: SlideTransition(position: slide, child: child),
        );
      },
      child: KeyedSubtree(
        key: ValueKey('${moduleId}_${UserSessionController.instance.currentUser.id}_$isDark'),
        child: _buildScreenForModule(moduleId, isDark),
      ),
    );
  }

  Widget _buildMobileBottomBar(
    BuildContext context,
    List<AppModuleSpec> authorizedModules,
  ) {
    final hasOverflow = authorizedModules.length > 4;
    final primaryModules =
        hasOverflow ? authorizedModules.take(3).toList() : authorizedModules;
    final activeIdx = _currentIndex.clamp(0, authorizedModules.length - 1);
    final barIndex =
        hasOverflow && activeIdx >= 3 ? 3 : activeIdx;

    return Container(
      decoration: BoxDecoration(
        color: AppColors.surface,
        border: Border(top: BorderSide(color: AppColors.border, width: 1)),
      ),
      child: BottomNavigationBar(
        currentIndex: barIndex,
        onTap: (idx) {
          if (hasOverflow && idx == 3) {
            _openMobileModulesSheet(context, authorizedModules, activeIdx);
            return;
          }
          setState(() => _currentIndex = idx);
        },
        backgroundColor: AppColors.surface,
        selectedItemColor: AppColors.primaryHover,
        unselectedItemColor: AppColors.textSecondary,
        type: BottomNavigationBarType.fixed,
        selectedLabelStyle: AppTypography.caption.copyWith(
          fontWeight: FontWeight.bold,
          fontSize: 11,
        ),
        unselectedLabelStyle: AppTypography.caption.copyWith(fontSize: 11),
        items: [
          for (final m in primaryModules)
            BottomNavigationBarItem(
              icon: Icon(m.icon),
              label: m.shortLabel,
            ),
          if (hasOverflow)
            const BottomNavigationBarItem(
              icon: Icon(Icons.apps_rounded),
              label: 'More',
            ),
        ],
      ),
    );
  }

  void _openMobileModulesSheet(
    BuildContext context,
    List<AppModuleSpec> authorizedModules,
    int activeIdx,
  ) {
    final overflowModules = authorizedModules.skip(3).toList();
    showModalBottomSheet<void>(
      context: context,
      backgroundColor: AppColors.surface,
      shape: const RoundedRectangleBorder(
        borderRadius: BorderRadius.vertical(top: Radius.circular(16)),
      ),
      builder: (ctx) => SafeArea(
        child: Padding(
          padding: const EdgeInsets.fromLTRB(16, 12, 16, 16),
          child: Column(
            mainAxisSize: MainAxisSize.min,
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text('Modules', style: AppTypography.h3),
              const SizedBox(height: 12),
              Flexible(
                child: GridView.builder(
                  shrinkWrap: true,
                  itemCount: overflowModules.length,
                  gridDelegate: const SliverGridDelegateWithFixedCrossAxisCount(
                    crossAxisCount: 3,
                    mainAxisSpacing: 8,
                    crossAxisSpacing: 8,
                    childAspectRatio: 1.35,
                  ),
                  itemBuilder: (_, i) {
                    final moduleIndex = i + 3;
                    final m = overflowModules[i];
                    final selected = moduleIndex == activeIdx;
                    return InkWell(
                      borderRadius: BorderRadius.circular(10),
                      onTap: () {
                        Navigator.pop(ctx);
                        setState(() => _currentIndex = moduleIndex);
                      },
                      child: Container(
                        padding: const EdgeInsets.all(8),
                        decoration: BoxDecoration(
                          color: selected
                              ? AppColors.primaryGlow
                              : AppColors.surfaceElevated,
                          borderRadius: BorderRadius.circular(10),
                          border: Border.all(
                            color: selected
                                ? AppColors.primary
                                : AppColors.border,
                          ),
                        ),
                        child: Column(
                          mainAxisAlignment: MainAxisAlignment.center,
                          children: [
                            Icon(
                              m.icon,
                              size: 20,
                              color: selected
                                  ? AppColors.primaryHover
                                  : AppColors.textSecondary,
                            ),
                            const SizedBox(height: 6),
                            Text(
                              m.shortLabel,
                              maxLines: 1,
                              overflow: TextOverflow.ellipsis,
                              style: AppTypography.caption.copyWith(
                                fontWeight: selected
                                    ? FontWeight.bold
                                    : FontWeight.w500,
                                color: selected
                                    ? AppColors.primaryHover
                                    : AppColors.textPrimary,
                              ),
                            ),
                          ],
                        ),
                      ),
                    );
                  },
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}
