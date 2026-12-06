import 'dart:math';

import 'package:flutter/material.dart';

import '../../core/auth/account_session_controller.dart';
import '../../core/auth/permission_service.dart';
import '../../core/theme/app_colors.dart';
import '../../core/theme/app_typography.dart';

class UserLoginPermissionsDialog extends StatefulWidget {
  final int initialTab;

  const UserLoginPermissionsDialog({super.key, this.initialTab = 0});

  @override
  State<UserLoginPermissionsDialog> createState() =>
      _UserLoginPermissionsDialogState();
}

class _UserLoginPermissionsDialogState extends State<UserLoginPermissionsDialog>
    with SingleTickerProviderStateMixin {
  late TabController _tabController;

  @override
  void initState() {
    super.initState();
    _tabController = TabController(
      length: 2,
      vsync: this,
      initialIndex: widget.initialTab.clamp(0, 1),
    );
    UserSessionController.instance.addListener(_onSessionChanged);
  }

  @override
  void dispose() {
    UserSessionController.instance.removeListener(_onSessionChanged);
    _tabController.dispose();
    super.dispose();
  }

  void _onSessionChanged() {
    if (mounted) setState(() {});
  }

  @override
  Widget build(BuildContext context) {
    final screenSize = MediaQuery.of(context).size;
    final dialogWidth = min(screenSize.width - 32, 720.0);
    final dialogHeight = min(screenSize.height - 48, 700.0);
    final currentUser = UserSessionController.instance.currentUser;

    return Dialog(
      backgroundColor: AppColors.surface,
      insetPadding: const EdgeInsets.symmetric(horizontal: 16, vertical: 24),
      shape: RoundedRectangleBorder(
        borderRadius: BorderRadius.circular(16),
        side: BorderSide(color: AppColors.border, width: 1),
      ),
      child: Container(
        width: dialogWidth,
        height: dialogHeight,
        padding: const EdgeInsets.all(20),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            // Top Bar: Title & Active User Badge
            Row(
              children: [
                Container(
                  width: 40,
                  height: 40,
                  decoration: BoxDecoration(
                    color: currentUser.avatarColor.withValues(alpha: 0.15),
                    borderRadius: BorderRadius.circular(10),
                    border: Border.all(
                      color: currentUser.avatarColor.withValues(alpha: 0.4),
                    ),
                  ),
                  child: Center(
                    child: Text(
                      currentUser.avatarInitials,
                      style: TextStyle(
                        color: currentUser.avatarColor,
                        fontWeight: FontWeight.bold,
                        fontSize: 16,
                      ),
                    ),
                  ),
                ),
                const SizedBox(width: 12),
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Wrap(
                        crossAxisAlignment: WrapCrossAlignment.center,
                        spacing: 8,
                        runSpacing: 4,
                        children: [
                          Text(
                            currentUser.name,
                            style: AppTypography.h3.copyWith(fontSize: 16),
                          ),
                          Container(
                            padding: const EdgeInsets.symmetric(
                              horizontal: 7,
                              vertical: 2,
                            ),
                            decoration: BoxDecoration(
                              color: currentUser.avatarColor.withValues(
                                alpha: 0.12,
                              ),
                              borderRadius: BorderRadius.circular(6),
                            ),
                            child: Text(
                              currentUser.roleTitle,
                              style: TextStyle(
                                fontSize: 10,
                                fontWeight: FontWeight.bold,
                                color: currentUser.avatarColor,
                              ),
                            ),
                          ),
                        ],
                      ),
                      const SizedBox(height: 2),
                      Text(
                        'Workspaces and bounded role permissions',
                        style: AppTypography.caption.copyWith(
                          color: AppColors.textMuted,
                          fontSize: 11,
                        ),
                      ),
                    ],
                  ),
                ),
                if (AccountSessionController.instance.isAccountSession)
                  IconButton(
                    icon: Icon(
                      Icons.phonelink_lock_outlined,
                      color: AppColors.primary,
                      size: 20,
                    ),
                    tooltip: 'Setup 2FA (Google / Microsoft Authenticator)',
                    onPressed: () {
                      Navigator.of(context).pop();
                      AccountSessionController.instance.configureTotp();
                    },
                  ),
                IconButton(
                  icon: Icon(
                    Icons.close,
                    color: AppColors.textSecondary,
                    size: 20,
                  ),
                  tooltip: 'Close',
                  onPressed: () => Navigator.of(context).pop(),
                ),
              ],
            ),
            const SizedBox(height: 16),

            // Tab Bar
            Container(
              decoration: BoxDecoration(
                color: AppColors.surfaceElevated,
                borderRadius: BorderRadius.circular(10),
                border: Border.all(color: AppColors.border),
              ),
              child: TabBar(
                controller: _tabController,
                indicatorColor: AppColors.primary,
                indicatorWeight: 3,
                labelColor: AppColors.primary,
                unselectedLabelColor: AppColors.textSecondary,
                labelStyle: AppTypography.bodySmall.copyWith(
                  fontWeight: FontWeight.bold,
                ),
                tabs: [
                  const Tab(
                    icon: Icon(Icons.people_outline, size: 16),
                    text: 'Workspace Profiles',
                  ),
                  Tab(
                    icon: const Icon(Icons.tune_outlined, size: 16),
                    text:
                        'Profile Permissions (${currentUser.activePermissions.length})',
                  ),
                ],
              ),
            ),
            const SizedBox(height: 16),

            // Tab Views
            Expanded(
              child: TabBarView(
                controller: _tabController,
                children: [
                  _buildProfilesTab(currentUser),
                  _buildPermissionsMatrixTab(currentUser),
                ],
              ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _buildProfilesTab(UserProfile currentUser) {
    final profiles = UserSessionController.instance.accountActive ? [currentUser] : UserSessionController.profiles;

    return ListView.separated(
      padding: const EdgeInsets.symmetric(vertical: 4),
      itemCount: profiles.length,
      separatorBuilder: (_, _) => const SizedBox(height: 10),
      itemBuilder: (context, index) {
        final profile = profiles[index];
        final isSelected = profile.id == currentUser.id;
        final modules = profile.accessibleModuleLabels;

        return Container(
          padding: const EdgeInsets.all(12),
          decoration: BoxDecoration(
            color: isSelected
                ? AppColors.primary.withValues(alpha: 0.06)
                : AppColors.surfaceElevated,
            borderRadius: BorderRadius.circular(12),
            border: Border.all(
              color: isSelected ? AppColors.primary : AppColors.border,
              width: isSelected ? 1.5 : 1,
            ),
          ),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Row(
                children: [
                  CircleAvatar(
                    radius: 18,
                    backgroundColor: profile.avatarColor,
                    child: Text(
                      profile.avatarInitials,
                      style: const TextStyle(
                        fontSize: 12,
                        color: Colors.white,
                        fontWeight: FontWeight.bold,
                      ),
                    ),
                  ),
                  const SizedBox(width: 12),
                  Expanded(
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Wrap(
                          crossAxisAlignment: WrapCrossAlignment.center,
                          spacing: 8,
                          runSpacing: 4,
                          children: [
                            Text(
                              profile.name,
                              style: AppTypography.bodySmall.copyWith(
                                fontWeight: FontWeight.bold,
                                fontSize: 13,
                              ),
                            ),
                            Container(
                              padding: const EdgeInsets.symmetric(
                                horizontal: 6,
                                vertical: 2,
                              ),
                              decoration: BoxDecoration(
                                color: profile.avatarColor.withValues(
                                  alpha: 0.12,
                                ),
                                borderRadius: BorderRadius.circular(4),
                              ),
                              child: Text(
                                profile.roleTitle,
                                style: TextStyle(
                                  fontSize: 10,
                                  fontWeight: FontWeight.bold,
                                  color: profile.avatarColor,
                                ),
                              ),
                            ),
                          ],
                        ),
                        Text(
                          profile.email,
                          style: AppTypography.caption.copyWith(
                            color: AppColors.textMuted,
                            fontSize: 11,
                          ),
                        ),
                      ],
                    ),
                  ),
                  if (isSelected)
                    Container(
                      padding: const EdgeInsets.symmetric(
                        horizontal: 10,
                        vertical: 5,
                      ),
                      decoration: BoxDecoration(
                        color: AppColors.success.withValues(alpha: 0.15),
                        borderRadius: BorderRadius.circular(8),
                        border: Border.all(
                          color: AppColors.success.withValues(alpha: 0.4),
                        ),
                      ),
                      child: Row(
                        mainAxisSize: MainAxisSize.min,
                        children: [
                          Icon(
                            Icons.check_circle,
                            size: 14,
                            color: AppColors.success,
                          ),
                          const SizedBox(width: 4),
                          Text(
                            'ACTIVE PROFILE',
                            style: TextStyle(
                              fontSize: 10,
                              fontWeight: FontWeight.bold,
                              color: AppColors.success,
                            ),
                          ),
                        ],
                      ),
                    )
                  else
                    ElevatedButton.icon(
                      style: ElevatedButton.styleFrom(
                        backgroundColor: AppColors.primary,
                        foregroundColor: Colors.white,
                        padding: const EdgeInsets.symmetric(
                          horizontal: 12,
                          vertical: 8,
                        ),
                        textStyle: const TextStyle(
                          fontSize: 11,
                          fontWeight: FontWeight.bold,
                        ),
                        shape: RoundedRectangleBorder(
                          borderRadius: BorderRadius.circular(8),
                        ),
                      ),
                      icon: const Icon(Icons.login, size: 14),
                      label: const Text('Open Profile'),
                      onPressed:
                          UserSessionController.instance.canSwitchDemoProfiles
                          ? () {
                              UserSessionController.instance.switchUser(
                                profile,
                              );
                              ScaffoldMessenger.of(context).showSnackBar(
                                SnackBar(
                                  content: Text('Opened ${profile.roleTitle}.'),
                                  backgroundColor: AppColors.primary,
                                  duration: const Duration(seconds: 2),
                                ),
                              );
                            }
                          : null,
                    ),
                ],
              ),
              const SizedBox(height: 10),
              // Accessible Modules Strip
              Row(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(
                    'Authorized Modules: ',
                    style: AppTypography.caption.copyWith(
                      color: AppColors.textSecondary,
                      fontSize: 10,
                      fontWeight: FontWeight.bold,
                    ),
                  ),
                  Expanded(
                    child: Wrap(
                      spacing: 6,
                      runSpacing: 4,
                      children: modules.map((m) {
                        return Container(
                          padding: const EdgeInsets.symmetric(
                            horizontal: 6,
                            vertical: 2,
                          ),
                          decoration: BoxDecoration(
                            color: AppColors.surface,
                            borderRadius: BorderRadius.circular(4),
                            border: Border.all(color: AppColors.border),
                          ),
                          child: Text(
                            m,
                            style: AppTypography.caption.copyWith(
                              fontSize: 9,
                              color: AppColors.textPrimary,
                              fontWeight: FontWeight.w600,
                            ),
                          ),
                        );
                      }).toList(),
                    ),
                  ),
                ],
              ),
            ],
          ),
        );
      },
    );
  }

  Widget _buildPermissionsMatrixTab(UserProfile currentUser) {
    final grouped = <String, List<PermissionMetadata>>{};
    for (final meta in PermissionMetadata.all) {
      grouped.putIfAbsent(meta.category, () => []).add(meta);
    }

    return Column(
      children: [
        // Action Bar for Permissions
        Container(
          padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 8),
          decoration: BoxDecoration(
            color: AppColors.surfaceElevated,
            borderRadius: BorderRadius.circular(8),
            border: Border.all(color: AppColors.border),
          ),
          child: Row(
            children: [
              Expanded(
                child: Text(
                  'Permissions for ${currentUser.roleTitle}. Role boundaries cannot be expanded from this screen.',
                  style: AppTypography.caption.copyWith(fontSize: 11),
                ),
              ),
              const SizedBox(width: 8),
              OutlinedButton.icon(
                style: OutlinedButton.styleFrom(
                  padding: const EdgeInsets.symmetric(
                    horizontal: 10,
                    vertical: 6,
                  ),
                  shape: RoundedRectangleBorder(
                    borderRadius: BorderRadius.circular(8),
                  ),
                ),
                icon: const Icon(Icons.restart_alt, size: 14),
                label: const Text(
                  'Reset to Role Defaults',
                  style: TextStyle(fontSize: 11),
                ),
                onPressed: null,
              ),
            ],
          ),
        ),
        const SizedBox(height: 10),

        // Scrollable Grouped Permissions List
        Expanded(
          child: ListView.builder(
            itemCount: grouped.keys.length,
            itemBuilder: (context, catIndex) {
              final category = grouped.keys.elementAt(catIndex);
              final items = grouped[category]!;

              return Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Padding(
                    padding: const EdgeInsets.symmetric(
                      vertical: 8,
                      horizontal: 4,
                    ),
                    child: Row(
                      children: [
                        Container(
                          width: 4,
                          height: 14,
                          decoration: BoxDecoration(
                            color: AppColors.primary,
                            borderRadius: BorderRadius.circular(2),
                          ),
                        ),
                        const SizedBox(width: 8),
                        Text(
                          category.toUpperCase(),
                          style: AppTypography.caption.copyWith(
                            fontWeight: FontWeight.bold,
                            letterSpacing: 0.8,
                            fontSize: 11,
                            color: AppColors.primaryHover,
                          ),
                        ),
                      ],
                    ),
                  ),
                  Container(
                    decoration: BoxDecoration(
                      color: AppColors.surfaceElevated,
                      borderRadius: BorderRadius.circular(10),
                      border: Border.all(color: AppColors.border),
                    ),
                    child: Material(
                      color: Colors.transparent,
                      child: Column(
                        children: items.map((meta) {
                          final isEnabled = currentUser.activePermissions
                              .contains(meta.permission);

                          return SwitchListTile(
                            dense: true,
                            value: isEnabled,
                            activeThumbColor: AppColors.primary,
                            title: Text(
                              meta.label,
                              style: AppTypography.bodySmall.copyWith(
                                fontWeight: FontWeight.bold,
                                fontSize: 12,
                              ),
                            ),
                            subtitle: Text(
                              meta.description,
                              style: AppTypography.caption.copyWith(
                                color: AppColors.textMuted,
                                fontSize: 10,
                              ),
                            ),
                            onChanged: null,
                          );
                        }).toList(),
                      ),
                    ),
                  ),
                  const SizedBox(height: 12),
                ],
              );
            },
          ),
        ),
      ],
    );
  }
}
