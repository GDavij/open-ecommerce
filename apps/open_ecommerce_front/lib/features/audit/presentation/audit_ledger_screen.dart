import 'package:flutter/material.dart';
import 'package:open_ecommerce_front/domains/audit/data/audit_api.dart';
import '../../../core/theme/app_colors.dart';
import '../../../core/theme/app_typography.dart';

class AuditLedgerScreen extends StatefulWidget {
  final AuditApi? apiClient;

  const AuditLedgerScreen({super.key, this.apiClient});

  @override
  State<AuditLedgerScreen> createState() => _AuditLedgerScreenState();
}

class _AuditLedgerScreenState extends State<AuditLedgerScreen> {
  late final AuditApi _api;
  bool _loading = true;
  List<Map<String, dynamic>> _entries = [];

  @override
  void initState() {
    super.initState();
    _api = widget.apiClient ?? AuditApi();
    _load();
  }

  Future<void> _load() async {
    setState(() => _loading = true);
    final entries = await _api.logs.getAuditLogs();
    if (!mounted) return;
    setState(() {
      _entries = entries;
      _loading = false;
    });
  }

  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.all(20),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Text('Audit ledger', style: AppTypography.h2),
          Text('Immutable entries from the Audit module.', style: AppTypography.caption),
          const SizedBox(height: 12),
          if (_loading)
            const Expanded(child: Center(child: CircularProgressIndicator()))
          else if (_entries.isEmpty)
            const Expanded(child: Center(child: Text('No audit entries.')))
          else
            Expanded(
              child: ListView.separated(
                itemCount: _entries.length,
                separatorBuilder: (_, _) => Divider(color: AppColors.border, height: 1),
                itemBuilder: (context, index) {
                  final entry = _entries[index];
                  final module = (entry['moduleName'] ?? '').toString();
                  final action = (entry['action'] ?? '').toString();
                  final when = (entry['timestampUtc'] ?? '').toString();
                  return ListTile(
                    title: Text('$module · $action'),
                    subtitle: Text(when, style: AppTypography.caption),
                  );
                },
              ),
            ),
        ],
      ),
    );
  }
}
