import 'package:flutter/material.dart';

import 'package:open_ecommerce_front/domains/administration/data/administration_api.dart';
import '../../../core/auth/permission_service.dart';
import '../../../core/models/saas_models.dart';
import '../../../core/theme/app_colors.dart';
import '../../../shared/components/user_login_permissions_dialog.dart';
import 'admin_governance_dialogs.dart';

enum _AdminSection { workspaces, accounts, collaborators, hubs, registrations }

class AdministrationScreen extends StatefulWidget {
  const AdministrationScreen({super.key});

  @override
  State<AdministrationScreen> createState() => _AdministrationScreenState();
}

class _AdministrationScreenState extends State<AdministrationScreen> {
  final _api = AdministrationApi();
  final _searchCtrl = TextEditingController();
  _AdminSection _section = _AdminSection.workspaces;
  bool _loading = false;

  List<TenantModel> _workspaces = [];
  List<Map<String, dynamic>> _accounts = [];
  List<Map<String, dynamic>> _collaborators = [];
  List<Map<String, dynamic>> _hubs = [];
  List<Map<String, dynamic>> _customers = [];

  @override
  void initState() {
    super.initState();
    _loadCurrentSection();
  }

  @override
  void dispose() {
    _searchCtrl.dispose();
    super.dispose();
  }

  bool get _supportsSearch =>
      _section == _AdminSection.accounts ||
      _section == _AdminSection.collaborators ||
      _section == _AdminSection.registrations;

  Future<void> _loadCurrentSection() async {
    setState(() => _loading = true);
    final query = _searchCtrl.text.trim();
    switch (_section) {
      case _AdminSection.workspaces:
        _workspaces = await _api.tenants.getTenants();
      case _AdminSection.accounts:
        _accounts = await _api.governance.getAccounts(searchTerm: query);
      case _AdminSection.collaborators:
        _collaborators = await _api.governance.getCollaborators(searchTerm: query);
      case _AdminSection.hubs:
        _hubs = await _api.governance.getHubs();
      case _AdminSection.registrations:
        _customers = await _api.governance.getCustomers(searchTerm: query);
    }
    if (mounted) setState(() => _loading = false);
  }

  Future<void> _runMutation(
    Future<bool> Function() action,
    String successMessage,
  ) async {
    final ok = await action();
    if (!mounted) return;
    ScaffoldMessenger.of(context).showSnackBar(
      SnackBar(
        content: Text(ok ? successMessage : 'Operation could not be completed.'),
        backgroundColor: ok ? AppColors.success : AppColors.error,
      ),
    );
    if (ok) await _loadCurrentSection();
  }

  @override
  Widget build(BuildContext context) => ListView(
    padding: const EdgeInsets.all(20),
    children: [
      Text('Administration', style: Theme.of(context).textTheme.headlineMedium),
      const SizedBox(height: 6),
      const Text(
        'Governance for workspaces, user accounts, collaborators, branches/hubs and customer registrations.',
      ),
      const SizedBox(height: 16),
      Wrap(
        spacing: 10,
        runSpacing: 10,
        children: [
          OutlinedButton.icon(
            icon: const Icon(Icons.policy_outlined),
            label: const Text('Inspect Access Roles'),
            onPressed: () => showDialog(
              context: context,
              builder: (_) => const UserLoginPermissionsDialog(initialTab: 1),
            ),
          ),
          OutlinedButton.icon(
            icon: const Icon(Icons.storage_outlined),
            label: const Text('Inspect System Status'),
            onPressed: _showSystemStatusDialog,
          ),
          IconButton(
            tooltip: 'Refresh',
            onPressed: _loadCurrentSection,
            icon: const Icon(Icons.refresh),
          ),
        ],
      ),
      const SizedBox(height: 16),
      SingleChildScrollView(
        scrollDirection: Axis.horizontal,
        child: SegmentedButton<_AdminSection>(
          segments: const [
            ButtonSegment(value: _AdminSection.workspaces, label: Text('Workspaces')),
            ButtonSegment(value: _AdminSection.accounts, label: Text('Accounts')),
            ButtonSegment(value: _AdminSection.collaborators, label: Text('Staff')),
            ButtonSegment(value: _AdminSection.hubs, label: Text('Branches')),
            ButtonSegment(value: _AdminSection.registrations, label: Text('Customers')),
          ],
          selected: {_section},
          onSelectionChanged: (s) {
            setState(() {
              _section = s.first;
              _searchCtrl.clear();
            });
            _loadCurrentSection();
          },
        ),
      ),
      if (_supportsSearch) ...[
        const SizedBox(height: 12),
        TextField(
          controller: _searchCtrl,
          decoration: InputDecoration(
            hintText: 'Filter by name or email...',
            prefixIcon: const Icon(Icons.search),
            suffixIcon: IconButton(
              tooltip: 'Search',
              icon: const Icon(Icons.arrow_forward),
              onPressed: _loadCurrentSection,
            ),
          ),
          onSubmitted: (_) => _loadCurrentSection(),
        ),
      ],
      const SizedBox(height: 16),
      if (_loading) const LinearProgressIndicator(),
      const SizedBox(height: 8),
      ..._buildSectionContent(),
    ],
  );

  Future<void> _showSystemStatusDialog() async {
    final status = await _api.database.getDatabaseStatus();
    if (!mounted) return;
    showDialog(
      context: context,
      builder: (_) => AlertDialog(
        title: const Text('System Status'),
        content: Text(
          status == null
              ? 'System status unavailable.'
              : 'Orders: ${status['orders']}\nShipments: ${status['shipments']}\nInvoices: ${status['invoices']}',
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(context),
            child: const Text('Close'),
          ),
        ],
      ),
    );
  }

  Widget _statusBadge(bool active, {String? activeLabel, String? inactiveLabel}) {
    final label = active ? (activeLabel ?? 'Active') : (inactiveLabel ?? 'Inactive');
    final color = active ? AppColors.success : AppColors.textMuted;
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 2),
      decoration: BoxDecoration(
        color: color.withValues(alpha: 0.12),
        borderRadius: BorderRadius.circular(12),
      ),
      child: Text(
        label,
        style: TextStyle(fontSize: 11, fontWeight: FontWeight.w600, color: color),
      ),
    );
  }

  List<Widget> _buildSectionContent() {
    switch (_section) {
      case _AdminSection.workspaces:
        return [
          Row(
            children: [
              Expanded(
                child: Text(
                  'Workspace Directory',
                  style: Theme.of(context).textTheme.titleLarge,
                ),
              ),
              const SizedBox(width: 8),
              FilledButton.icon(
                onPressed: () => _runMutation(
                  () => showCreateWorkspaceDialog(context, _api),
                  'Workspace created.',
                ),
                icon: const Icon(Icons.add),
                label: const Text('New'),
              ),
            ],
          ),
          const SizedBox(height: 8),
          if (_workspaces.isEmpty && !_loading)
            const Text('No workspaces available.')
          else
            ..._workspaces.map(
              (tenant) => Card(
                margin: const EdgeInsets.only(bottom: 8),
                child: ListTile(
                  leading: const Icon(Icons.business_outlined),
                  title: Text(tenant.name),
                  subtitle: Text('${tenant.slug} • ${tenant.tierName}'),
                  trailing: Switch(
                    value: tenant.status != 2,
                    onChanged: (v) => _runMutation(
                      () => _api.tenants.setTenantStatus(tenant.id, active: v),
                      v ? 'Workspace activated.' : 'Workspace suspended.',
                    ),
                  ),
                ),
              ),
            ),
          const SizedBox(height: 20),
          Text('Workspace Profiles', style: Theme.of(context).textTheme.titleLarge),
          ...UserSessionController.availableProfiles.map(
            (profile) => ListTile(
              leading: Icon(
                profile.role == AppRole.administrator
                    ? Icons.admin_panel_settings_outlined
                    : Icons.workspaces_outline,
              ),
              title: Text(profile.roleTitle),
              subtitle: Text(profile.accessibleModuleLabels.join(', ')),
            ),
          ),
        ];

      case _AdminSection.accounts:
        if (_accounts.isEmpty && !_loading) {
          return const [Text('No user accounts returned.')];
        }
        return _accounts.map((acc) {
          final id = acc['id']?.toString() ?? '';
          final active = acc['active'] == true;
          final isStaff = acc['accountType']?.toString() == 'Staff';
          return Card(
            margin: const EdgeInsets.only(bottom: 8),
            child: ListTile(
              leading: Icon(isStaff ? Icons.badge_outlined : Icons.person_outline),
              title: Text(acc['email']?.toString() ?? 'Unknown'),
              subtitle: Wrap(
                spacing: 8,
                crossAxisAlignment: WrapCrossAlignment.center,
                children: [
                  Text('${acc['accountType']} • ${acc['role'] ?? 'Customer'}'),
                  _statusBadge(active),
                ],
              ),
              trailing: Wrap(
                spacing: 4,
                children: [
                  if (isStaff)
                    IconButton(
                      tooltip: 'Assign role',
                      icon: const Icon(Icons.manage_accounts_outlined),
                      onPressed: () => _runMutation(
                        () => showAssignRoleDialog(context, _api, acc),
                        'Account role updated.',
                      ),
                    ),
                  Switch(
                    value: active,
                    onChanged: (v) => _runMutation(
                      () => _api.governance.setAccountStatus(id, active: v),
                      v ? 'Account activated.' : 'Account deactivated.',
                    ),
                  ),
                ],
              ),
            ),
          );
        }).toList();

      case _AdminSection.collaborators:
        if (_collaborators.isEmpty && !_loading) {
          return const [Text('No collaborators returned.')];
        }
        return _collaborators.map((col) {
          final id = col['id']?.toString() ?? '';
          final active = !(col['deleted'] == true || col['isDeleted'] == true);
          final name = '${col['firstName'] ?? ''} ${col['lastName'] ?? ''}'.trim();
          return Card(
            margin: const EdgeInsets.only(bottom: 8),
            child: ListTile(
              leading: const Icon(Icons.engineering_outlined),
              title: Text(name.isEmpty ? (col['email']?.toString() ?? id) : name),
              subtitle: Wrap(
                spacing: 8,
                crossAxisAlignment: WrapCrossAlignment.center,
                children: [
                  Text('${col['email'] ?? ''} • ${col['phone'] ?? 'No phone'}'),
                  _statusBadge(active),
                ],
              ),
              trailing: Wrap(
                spacing: 4,
                children: [
                  IconButton(
                    tooltip: 'Edit collaborator',
                    icon: const Icon(Icons.edit_outlined),
                    onPressed: () => _runMutation(
                      () => showEditCollaboratorDialog(context, _api, col),
                      'Collaborator updated.',
                    ),
                  ),
                  Switch(
                    value: active,
                    onChanged: (v) => _runMutation(
                      () => _api.governance.setCollaboratorStatus(id, active: v),
                      v ? 'Collaborator activated.' : 'Collaborator deactivated.',
                    ),
                  ),
                ],
              ),
            ),
          );
        }).toList();

      case _AdminSection.hubs:
        return [
          Row(
            children: [
              Expanded(
                child: Text(
                  'Branches & Hubs',
                  style: Theme.of(context).textTheme.titleLarge,
                ),
              ),
              const SizedBox(width: 8),
              FilledButton.icon(
                onPressed: () => _runMutation(
                  () => showCreateHubDialog(context, _api),
                  'Branch / hub created.',
                ),
                icon: const Icon(Icons.add),
                label: const Text('New'),
              ),
            ],
          ),
          const SizedBox(height: 8),
          if (_hubs.isEmpty && !_loading)
            const Text('No branches or hubs found.')
          else
            ..._hubs.map((hub) {
              final id = hub['id']?.toString() ?? '';
              final active = hub['status']?.toString().toLowerCase() == 'active';
              return Card(
                margin: const EdgeInsets.only(bottom: 8),
                child: ListTile(
                  leading: const Icon(Icons.store_mall_directory_outlined),
                  title: Text('${hub['code'] ?? ''} • ${hub['name'] ?? ''}'),
                  subtitle: Wrap(
                    spacing: 8,
                    crossAxisAlignment: WrapCrossAlignment.center,
                    children: [
                      Text('${hub['type'] ?? ''} • ${hub['city'] ?? ''}/${hub['state'] ?? ''}'),
                      _statusBadge(active),
                    ],
                  ),
                  trailing: Wrap(
                    spacing: 4,
                    children: [
                      IconButton(
                        tooltip: 'Edit hub',
                        icon: const Icon(Icons.edit_outlined),
                        onPressed: () => _runMutation(
                          () => showEditHubDialog(context, _api, hub),
                          'Branch / hub updated.',
                        ),
                      ),
                      Switch(
                        value: active,
                        onChanged: (v) => _runMutation(
                          () => _api.governance.setHubStatus(id, active: v),
                          v ? 'Branch / hub activated.' : 'Branch / hub deactivated.',
                        ),
                      ),
                    ],
                  ),
                ),
              );
            }),
        ];

      case _AdminSection.registrations:
        if (_customers.isEmpty && !_loading) {
          return const [Text('No customer registrations returned.')];
        }
        return _customers.map((cust) {
          final id = cust['id']?.toString() ?? '';
          final active = cust['active'] != false;
          final name = '${cust['firstName'] ?? ''} ${cust['lastName'] ?? ''}'.trim();
          return Card(
            margin: const EdgeInsets.only(bottom: 8),
            child: ListTile(
              leading: const Icon(Icons.person_pin_outlined),
              title: Text(name.isEmpty ? (cust['email']?.toString() ?? id) : name),
              subtitle: Wrap(
                spacing: 8,
                crossAxisAlignment: WrapCrossAlignment.center,
                children: [
                  Text('${cust['email'] ?? ''}'),
                  _statusBadge(active),
                ],
              ),
              trailing: Switch(
                value: active,
                onChanged: (v) => _runMutation(
                  () => _api.governance.setCustomerStatus(id, active: v),
                  v ? 'Customer activated.' : 'Customer deactivated.',
                ),
              ),
            ),
          );
        }).toList();
    }
  }
}
