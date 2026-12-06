import 'package:flutter/material.dart';

import 'package:open_ecommerce_front/domains/administration/data/administration_api.dart';

Future<bool> showCreateWorkspaceDialog(
  BuildContext context,
  AdministrationApi api,
) async {
  final nameCtrl = TextEditingController();
  final slugCtrl = TextEditingController();
  var tier = 'Starter';

  final result = await showDialog<bool>(
    context: context,
    builder: (ctx) => StatefulBuilder(
      builder: (ctx, setDialogState) => AlertDialog(
        title: const Text('New Workspace'),
        content: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            TextField(
              controller: nameCtrl,
              decoration: const InputDecoration(labelText: 'Name'),
            ),
            const SizedBox(height: 12),
            TextField(
              controller: slugCtrl,
              decoration: const InputDecoration(labelText: 'Slug (e.g. sp-branch)'),
            ),
            const SizedBox(height: 12),
            DropdownButtonFormField<String>(
              initialValue: tier,
              decoration: const InputDecoration(labelText: 'Tier'),
              items: const [
                DropdownMenuItem(value: 'Starter', child: Text('Starter')),
                DropdownMenuItem(value: 'Growth', child: Text('Growth')),
                DropdownMenuItem(value: 'Enterprise', child: Text('Enterprise')),
              ],
              onChanged: (v) => setDialogState(() => tier = v ?? 'Starter'),
            ),
          ],
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(ctx, false),
            child: const Text('Cancel'),
          ),
          FilledButton(
            onPressed: () async {
              if (nameCtrl.text.trim().isEmpty || slugCtrl.text.trim().isEmpty) {
                return;
              }
              final ok = await api.tenants.createTenant(
                name: nameCtrl.text.trim(),
                slug: slugCtrl.text.trim(),
                tierName: tier,
              );
              if (ctx.mounted) Navigator.pop(ctx, ok != null);
            },
            child: const Text('Create'),
          ),
        ],
      ),
    ),
  );
  return result == true;
}

Future<bool> showCreateHubDialog(
  BuildContext context,
  AdministrationApi api,
) async {
  final codeCtrl = TextEditingController();
  final nameCtrl = TextEditingController();
  final cityCtrl = TextEditingController();
  final stateCtrl = TextEditingController();
  var type = 'Branch';

  final result = await showDialog<bool>(
    context: context,
    builder: (ctx) => StatefulBuilder(
      builder: (ctx, setDialogState) => AlertDialog(
        title: const Text('New Branch / Logistics Hub'),
        content: SingleChildScrollView(
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              TextField(
                controller: codeCtrl,
                decoration: const InputDecoration(labelText: 'Code (e.g. HUB-SP-01)'),
              ),
              const SizedBox(height: 10),
              TextField(
                controller: nameCtrl,
                decoration: const InputDecoration(labelText: 'Name'),
              ),
              const SizedBox(height: 10),
              DropdownButtonFormField<String>(
                initialValue: type,
                decoration: const InputDecoration(labelText: 'Type'),
                items: const [
                  DropdownMenuItem(value: 'Branch', child: Text('Branch')),
                  DropdownMenuItem(
                    value: 'DistributionCenter',
                    child: Text('Distribution Center'),
                  ),
                  DropdownMenuItem(value: 'PickupPoint', child: Text('Pickup Point')),
                ],
                onChanged: (v) => setDialogState(() => type = v ?? 'Branch'),
              ),
              const SizedBox(height: 10),
              TextField(
                controller: cityCtrl,
                decoration: const InputDecoration(labelText: 'City'),
              ),
              const SizedBox(height: 10),
              TextField(
                controller: stateCtrl,
                decoration: const InputDecoration(labelText: 'State (UF)'),
              ),
            ],
          ),
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(ctx, false),
            child: const Text('Cancel'),
          ),
          FilledButton(
            onPressed: () async {
              if (codeCtrl.text.trim().isEmpty || nameCtrl.text.trim().isEmpty) {
                return;
              }
              final ok = await api.governance.createHub({
                'code': codeCtrl.text.trim(),
                'name': nameCtrl.text.trim(),
                'type': type,
                'city': cityCtrl.text.trim(),
                'state': stateCtrl.text.trim(),
              });
              if (ctx.mounted) Navigator.pop(ctx, ok);
            },
            child: const Text('Create'),
          ),
        ],
      ),
    ),
  );
  return result == true;
}

Future<bool> showEditCollaboratorDialog(
  BuildContext context,
  AdministrationApi api,
  Map<String, dynamic> col,
) async {
  final id = col['id']?.toString() ?? '';
  final firstCtrl = TextEditingController(text: col['firstName']?.toString() ?? '');
  final lastCtrl = TextEditingController(text: col['lastName']?.toString() ?? '');
  final emailCtrl = TextEditingController(text: col['email']?.toString() ?? '');
  final phoneCtrl = TextEditingController(text: col['phone']?.toString() ?? '');

  final result = await showDialog<bool>(
    context: context,
    builder: (ctx) => AlertDialog(
      title: const Text('Edit Collaborator'),
      content: SingleChildScrollView(
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            TextField(
              controller: firstCtrl,
              decoration: const InputDecoration(labelText: 'First Name'),
            ),
            const SizedBox(height: 10),
            TextField(
              controller: lastCtrl,
              decoration: const InputDecoration(labelText: 'Last Name'),
            ),
            const SizedBox(height: 10),
            TextField(
              controller: emailCtrl,
              decoration: const InputDecoration(labelText: 'Email'),
            ),
            const SizedBox(height: 10),
            TextField(
              controller: phoneCtrl,
              decoration: const InputDecoration(labelText: 'Phone'),
            ),
          ],
        ),
      ),
      actions: [
        TextButton(
          onPressed: () => Navigator.pop(ctx, false),
          child: const Text('Cancel'),
        ),
        FilledButton(
          onPressed: () async {
            final ok = await api.governance.updateCollaborator(id, {
              'firstName': firstCtrl.text.trim(),
              'lastName': lastCtrl.text.trim(),
              'email': emailCtrl.text.trim(),
              'phone': phoneCtrl.text.trim(),
            });
            if (ctx.mounted) Navigator.pop(ctx, ok);
          },
          child: const Text('Save'),
        ),
      ],
    ),
  );
  return result == true;
}

Future<bool> showEditHubDialog(
  BuildContext context,
  AdministrationApi api,
  Map<String, dynamic> hub,
) async {
  final id = hub['id']?.toString() ?? '';
  final nameCtrl = TextEditingController(text: hub['name']?.toString() ?? '');
  final cityCtrl = TextEditingController(text: hub['city']?.toString() ?? '');
  final stateCtrl = TextEditingController(text: hub['state']?.toString() ?? '');
  const types = ['Branch', 'DistributionCenter', 'PickupPoint'];
  var type = hub['type']?.toString() ?? 'Branch';
  if (!types.contains(type)) type = 'Branch';

  final result = await showDialog<bool>(
    context: context,
    builder: (ctx) => StatefulBuilder(
      builder: (ctx, setDialogState) => AlertDialog(
        title: Text('Edit ${hub['code'] ?? 'Branch / Hub'}'),
        content: SingleChildScrollView(
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              TextField(
                controller: nameCtrl,
                decoration: const InputDecoration(labelText: 'Name'),
              ),
              const SizedBox(height: 10),
              DropdownButtonFormField<String>(
                initialValue: type,
                decoration: const InputDecoration(labelText: 'Type'),
                items: const [
                  DropdownMenuItem(value: 'Branch', child: Text('Branch')),
                  DropdownMenuItem(
                    value: 'DistributionCenter',
                    child: Text('Distribution Center'),
                  ),
                  DropdownMenuItem(value: 'PickupPoint', child: Text('Pickup Point')),
                ],
                onChanged: (v) => setDialogState(() => type = v ?? type),
              ),
              const SizedBox(height: 10),
              TextField(
                controller: cityCtrl,
                decoration: const InputDecoration(labelText: 'City'),
              ),
              const SizedBox(height: 10),
              TextField(
                controller: stateCtrl,
                decoration: const InputDecoration(labelText: 'State (UF)'),
              ),
            ],
          ),
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(ctx, false),
            child: const Text('Cancel'),
          ),
          FilledButton(
            onPressed: () async {
              final ok = await api.governance.updateHub(id, {
                'name': nameCtrl.text.trim(),
                'type': type,
                'city': cityCtrl.text.trim(),
                'state': stateCtrl.text.trim(),
              });
              if (ctx.mounted) Navigator.pop(ctx, ok);
            },
            child: const Text('Save'),
          ),
        ],
      ),
    ),
  );
  return result == true;
}

Future<bool> showAssignRoleDialog(
  BuildContext context,
  AdministrationApi api,
  Map<String, dynamic> account,
) async {
  final id = account['id']?.toString() ?? '';
  const roles = [
    'Administrator',
    'Executive',
    'Finance',
    'Logistics',
    'Driver',
    'Stock',
    'HR',
    'Sales',
    'Fiscal',
    'Billing',
    'Developer',
    'Auditor',
  ];
  var selectedRole = account['role']?.toString() ?? 'Driver';
  if (!roles.contains(selectedRole)) selectedRole = roles.first;

  final result = await showDialog<bool>(
    context: context,
    builder: (ctx) => StatefulBuilder(
      builder: (ctx, setDialogState) => AlertDialog(
        title: const Text('Assign Role'),
        content: DropdownButtonFormField<String>(
          initialValue: selectedRole,
          decoration: const InputDecoration(labelText: 'Role'),
          items: roles
              .map((r) => DropdownMenuItem(value: r, child: Text(r)))
              .toList(),
          onChanged: (v) => setDialogState(() => selectedRole = v ?? selectedRole),
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(ctx, false),
            child: const Text('Cancel'),
          ),
          FilledButton(
            onPressed: () async {
              final ok = await api.governance.updateAccountRole(
                id,
                role: selectedRole,
              );
              if (ctx.mounted) Navigator.pop(ctx, ok);
            },
            child: const Text('Save'),
          ),
        ],
      ),
    ),
  );
  return result == true;
}
