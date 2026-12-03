import 'account_actions.dart';
import 'package:flutter/material.dart';
import '../../core/auth/permission_service.dart';
import '../../core/models/saas_models.dart';
import 'package:open_ecommerce_front/domains/administration/application/tenant_controller.dart';
import '../../core/theme/app_colors.dart';
import '../../core/theme/app_theme.dart';
import '../../core/theme/app_typography.dart';
import 'user_login_permissions_dialog.dart';

class NavItem {
  final String label;
  final IconData icon;
  final String? badge;

  const NavItem({required this.label, required this.icon, this.badge});
}

class BespokeSidebar extends StatelessWidget {
  final int selectedIndex;
  final ValueChanged<int> onItemSelected;
  final List<NavItem> items;

  const BespokeSidebar({
    super.key,
    required this.selectedIndex,
    required this.onItemSelected,
    required this.items,
  });

  @override
  Widget build(BuildContext context) {
    return ListenableBuilder(
      listenable: ThemeController.mode,
      builder: (context, _) {
        final isDark = ThemeController.isDark;
        return Container(
          width: 250,
          decoration: BoxDecoration(
            color: AppColors.surface,
            border: Border(right: BorderSide(color: AppColors.border, width: 1)),
          ),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              // Logo & Organization Header
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 20),
                decoration: BoxDecoration(
                  border: Border(bottom: BorderSide(color: AppColors.border, width: 1)),
                ),
                child: Row(
                  children: [
                    Container(
                      width: 32,
                      height: 32,
                      decoration: BoxDecoration(
                        color: AppColors.primary,
                        borderRadius: BorderRadius.circular(8),
                        boxShadow: const [
                          BoxShadow(color: AppColors.primaryGlow, blurRadius: 10, spreadRadius: 1),
                        ],
                      ),
                      child: const Center(
                        child: Icon(Icons.hub_outlined, color: Colors.white, size: 18),
                      ),
                    ),
                    const SizedBox(width: 10),
                    Expanded(
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          Text('Open Ecommerce', style: AppTypography.h3.copyWith(fontSize: 14), overflow: TextOverflow.ellipsis),
                          Text('ENTERPRISE ERP/LOGISTICS', style: AppTypography.caption.copyWith(fontSize: 9, letterSpacing: 0.8), overflow: TextOverflow.ellipsis),
                        ],
                      ),
                    ),
                    IconButton(
                      tooltip: isDark ? 'Switch to Light Theme' : 'Switch to Dark Theme',
                      icon: Icon(
                        isDark ? Icons.light_mode_outlined : Icons.dark_mode_outlined,
                        size: 18,
                        color: isDark ? Colors.amber : AppColors.primary,
                      ),
                      onPressed: () {
                        ThemeController.toggleTheme();
                      },
                    ),
                  ],
                ),
              ),

              // Active Tenant & Storefront Switcher
              ListenableBuilder(
                listenable: TenantController.instance,
                builder: (context, _) {
                  final currentTenant = TenantController.instance.currentTenant;
                  final tenants = TenantController.instance.availableTenants;
                  return Container(
                    margin: const EdgeInsets.only(left: 12, right: 12, top: 10, bottom: 2),
                    padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 8),
                    decoration: BoxDecoration(
                      color: AppColors.surfaceElevated.withValues(alpha: 0.6),
                      borderRadius: BorderRadius.circular(10),
                      border: Border.all(color: AppColors.primary.withValues(alpha: 0.3)),
                    ),
                    child: PopupMenuButton<TenantModel>(
                      enabled: UserSessionController.instance.hasPermission(AppPermission.administrationManageTenants),
                      tooltip: 'Switch Active Tenant / Storefront',
                      color: AppColors.surface,
                      shape: RoundedRectangleBorder(
                        borderRadius: BorderRadius.circular(12),
                        side: BorderSide(color: AppColors.border),
                      ),
                      onSelected: (tenant) => TenantController.instance.switchTenant(tenant.id),
                      itemBuilder: (context) => tenants.map((t) {
                        final isCurrent = t.id == currentTenant.id;
                        return PopupMenuItem<TenantModel>(
                          value: t,
                          child: Row(
                            children: [
                              Container(
                                width: 28,
                                height: 28,
                                decoration: BoxDecoration(
                                  color: AppColors.primary.withValues(alpha: 0.15),
                                  borderRadius: BorderRadius.circular(6),
                                  border: Border.all(
                                    color: isCurrent ? AppColors.primary : AppColors.border,
                                  ),
                                ),
                                child: Center(
                                  child: Icon(
                                    t.planTier == 2
                                        ? Icons.corporate_fare_rounded
                                        : t.planTier == 1
                                            ? Icons.local_shipping_rounded
                                            : Icons.store_rounded,
                                    size: 16,
                                    color: AppColors.primary,
                                  ),
                                ),
                              ),
                              const SizedBox(width: 10),
                              Expanded(
                                child: Column(
                                  crossAxisAlignment: CrossAxisAlignment.start,
                                  mainAxisSize: MainAxisSize.min,
                                  children: [
                                    Row(
                                      children: [
                                        Expanded(
                                          child: Text(
                                            t.name,
                                            style: AppTypography.bodySmall.copyWith(
                                              fontWeight: FontWeight.bold,
                                              color: AppColors.textPrimary,
                                            ),
                                            overflow: TextOverflow.ellipsis,
                                          ),
                                        ),
                                        if (isCurrent) ...[
                                          const SizedBox(width: 4),
                                          Icon(Icons.check, size: 14, color: AppColors.success),
                                        ],
                                      ],
                                    ),
                                    Text(
                                      '${t.planTierName} • ${t.maxMonthlyShipments} ship/mo',
                                      style: AppTypography.caption.copyWith(color: AppColors.textMuted, fontSize: 10),
                                    ),
                                  ],
                                ),
                              ),
                            ],
                          ),
                        );
                      }).toList(),
                      child: Row(
                        children: [
                          Container(
                            width: 24,
                            height: 24,
                            decoration: BoxDecoration(
                              color: AppColors.primary.withValues(alpha: 0.15),
                              borderRadius: BorderRadius.circular(6),
                            ),
                            child: Center(
                              child: Icon(
                                currentTenant.planTier == 2
                                    ? Icons.corporate_fare_rounded
                                    : currentTenant.planTier == 1
                                        ? Icons.local_shipping_rounded
                                        : Icons.store_rounded,
                                size: 14,
                                color: AppColors.primary,
                              ),
                            ),
                          ),
                          const SizedBox(width: 8),
                          Expanded(
                            child: Column(
                              crossAxisAlignment: CrossAxisAlignment.start,
                              mainAxisSize: MainAxisSize.min,
                              children: [
                                Text(
                                  currentTenant.name,
                                  style: AppTypography.bodySmall.copyWith(
                                    fontWeight: FontWeight.bold,
                                    color: AppColors.textPrimary,
                                    fontSize: 11,
                                  ),
                                  overflow: TextOverflow.ellipsis,
                                ),
                                Text(
                                  'STOREFRONT • ${currentTenant.planTierName.toUpperCase()}',
                                  style: AppTypography.caption.copyWith(
                                    color: AppColors.primaryHover,
                                    fontSize: 9,
                                    fontWeight: FontWeight.w600,
                                    letterSpacing: 0.5,
                                  ),
                                  overflow: TextOverflow.ellipsis,
                                ),
                              ],
                            ),
                          ),
                          Icon(Icons.unfold_more_rounded, size: 16, color: AppColors.textMuted),
                        ],
                      ),
                    ),
                  );
                },
              ),

              // Active User & Deep Permission Role Switcher
          ListenableBuilder(
            listenable: UserSessionController.instance,
            builder: (context, _) {
              final user = UserSessionController.instance.currentUser;
              return Container(
                margin: const EdgeInsets.symmetric(horizontal: 12, vertical: 12),
                padding: const EdgeInsets.all(10),
                decoration: BoxDecoration(
                  color: AppColors.surfaceElevated,
                  borderRadius: BorderRadius.circular(10),
                  border: Border.all(color: AppColors.border),
                ),
                child: PopupMenuButton<UserProfile>(
                  enabled: UserSessionController.instance.canSwitchDemoProfiles,
                  tooltip: 'Switch Active Role / User Profile',
                  color: AppColors.surface,
                  shape: RoundedRectangleBorder(
                    borderRadius: BorderRadius.circular(12),
                    side: BorderSide(color: AppColors.border),
                  ),
                  onSelected: (profile) => UserSessionController.instance.switchUser(profile),
                  itemBuilder: (context) => UserSessionController.availableProfiles.map((p) {
                    final isCurrent = p.id == user.id;
                    return PopupMenuItem<UserProfile>(
                      value: p,
                      child: Row(
                        children: [
                          CircleAvatar(
                            radius: 12,
                            backgroundColor: p.avatarColor,
                            child: Text(
                              p.avatarInitials,
                              style: const TextStyle(fontSize: 10, color: Colors.white, fontWeight: FontWeight.bold),
                            ),
                          ),
                          const SizedBox(width: 10),
                          Expanded(
                            child: Column(
                              crossAxisAlignment: CrossAxisAlignment.start,
                              mainAxisSize: MainAxisSize.min,
                              children: [
                                Row(
                                  children: [
                                    Text(
                                      p.name,
                                      style: AppTypography.bodySmall.copyWith(
                                        fontWeight: FontWeight.bold,
                                        color: AppColors.textPrimary,
                                      ),
                                    ),
                                    if (isCurrent) ...[
                                      const SizedBox(width: 6),
                                      Icon(Icons.check, size: 14, color: AppColors.success),
                                    ],
                                  ],
                                ),
                                Text(
                                  p.roleTitle,
                                  style: AppTypography.caption.copyWith(color: AppColors.textMuted, fontSize: 10),
                                ),
                              ],
                            ),
                          ),
                        ],
                      ),
                    );
                  }).toList(),
                  child: Row(
                    children: [
                      CircleAvatar(
                        radius: 14,
                        backgroundColor: user.avatarColor,
                        child: Text(
                          user.avatarInitials,
                          style: const TextStyle(fontSize: 11, color: Colors.white, fontWeight: FontWeight.bold),
                        ),
                      ),
                      const SizedBox(width: 10),
                      Expanded(
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          mainAxisSize: MainAxisSize.min,
                          children: [
                            Text(
                              user.name,
                              style: AppTypography.bodySmall.copyWith(
                                fontWeight: FontWeight.bold,
                                color: AppColors.textPrimary,
                              ),
                              overflow: TextOverflow.ellipsis,
                            ),
                            Text(
                              user.roleTitle,
                              style: AppTypography.caption.copyWith(color: AppColors.primaryHover, fontSize: 10),
                              overflow: TextOverflow.ellipsis,
                            ),
                          ],
                        ),
                      ),
                      Icon(Icons.arrow_drop_down, size: 18, color: AppColors.textMuted),
                    ],
                  ),
                ),
              );
            },
          ),

          // Change Permissions & Login Dialog Trigger
          ListenableBuilder(
            listenable: UserSessionController.instance,
            builder: (context, _) {
              final user = UserSessionController.instance.currentUser;
              return InkWell(
                onTap: () {
                  showDialog(
                    context: context,
                    builder: (_) => const UserLoginPermissionsDialog(initialTab: 1),
                  );
                },
                borderRadius: BorderRadius.circular(8),
                child: Container(
                  margin: const EdgeInsets.fromLTRB(12, 0, 12, 8),
                  padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 6),
                  decoration: BoxDecoration(
                    color: AppColors.primary.withValues(alpha: 0.08),
                    borderRadius: BorderRadius.circular(8),
                    border: Border.all(color: AppColors.primary.withValues(alpha: 0.2)),
                  ),
                  child: Row(
                    children: [
                      Icon(Icons.tune_outlined, size: 13, color: AppColors.primary),
                      const SizedBox(width: 8),
                      Expanded(
                        child: Text(
                          'Permissions (${user.activePermissions.length}/${AppPermission.values.length})',
                          style: AppTypography.caption.copyWith(
                            color: AppColors.primaryHover,
                            fontSize: 10,
                            fontWeight: FontWeight.bold,
                          ),
                          overflow: TextOverflow.ellipsis,
                        ),
                      ),
                      Icon(Icons.arrow_forward_ios, size: 10, color: AppColors.primary),
                    ],
                  ),
                ),
              );
            },
          ),

          Padding(
            padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 4),
            child: Text('NAVIGATION', style: AppTypography.caption.copyWith(fontSize: 10, letterSpacing: 1.2)),
          ),

          // Menu items
          Expanded(
            child: ListView.separated(
              padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
              itemCount: items.length,
              separatorBuilder: (_, _) => const SizedBox(height: 4),
              itemBuilder: (context, index) {
                final item = items[index];
                final isSelected = selectedIndex == index;

                return InkWell(
                  onTap: () => onItemSelected(index),
                  borderRadius: BorderRadius.circular(8),
                  child: Container(
                    padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 10),
                    decoration: BoxDecoration(
                      color: isSelected ? AppColors.surfaceElevated : Colors.transparent,
                      borderRadius: BorderRadius.circular(8),
                      border: isSelected ? Border.all(color: AppColors.border) : null,
                    ),
                    child: Row(
                      children: [
                        Icon(
                          item.icon,
                          size: 18,
                          color: isSelected ? AppColors.primaryHover : AppColors.textSecondary,
                        ),
                        const SizedBox(width: 12),
                        Expanded(
                          child: Text(
                            item.label,
                            style: AppTypography.bodyMedium.copyWith(
                              color: isSelected ? AppColors.textPrimary : AppColors.textSecondary,
                              fontWeight: isSelected ? FontWeight.w600 : FontWeight.w400,
                            ),
                          ),
                        ),
                        if (item.badge != null)
                          ExcludeSemantics(
                            child: Container(
                            padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 2),
                            decoration: BoxDecoration(
                              color: isSelected ? AppColors.primaryGlow : AppColors.surfaceOverlay,
                              borderRadius: BorderRadius.circular(10),
                            ),
                            child: Text(
                              item.badge!,
                              style: AppTypography.caption.copyWith(
                                color: isSelected ? AppColors.primaryHover : AppColors.textMuted,
                                fontSize: 10,
                                fontWeight: FontWeight.w600,
                              ),
                            ),
                          ),
                          ),
                      ],
                    ),
                  ),
                );
              },
            ),
          ),

          const AccountActions(),

          // System footer with OIDC & Connected Status + Theme Toggle
          Container(
            padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 12),
            decoration: BoxDecoration(
              border: Border(top: BorderSide(color: AppColors.border, width: 1)),
            ),
            child: Row(
              children: [
                Container(
                  width: 8,
                  height: 8,
                  decoration: BoxDecoration(
                    color: AppColors.success,
                    shape: BoxShape.circle,
                  ),
                ),
                const SizedBox(width: 10),
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text('Core API v1 (Online)', style: AppTypography.caption.copyWith(color: AppColors.textPrimary)),
                      Text('.NET 10 • OIDC Keycloak', style: AppTypography.caption.copyWith(fontSize: 10)),
                    ],
                  ),
                ),
                IconButton(
                  tooltip: AppColors.isDark ? 'Switch to Light Theme' : 'Switch to Dark Theme',
                  icon: Icon(
                    AppColors.isDark ? Icons.light_mode_outlined : Icons.dark_mode_outlined,
                    size: 18,
                    color: AppColors.textSecondary,
                  ),
                  onPressed: () {
                    ThemeController.toggleTheme();
                  },
                ),
              ],
            ),
          ),
        ],
      ),
    );
  },
);
}
}
