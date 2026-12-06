import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import '../../../core/models/saas_models.dart';
import 'package:open_ecommerce_front/domains/developer/data/developer_api.dart';
import '../../../core/theme/app_colors.dart';
import '../../../core/theme/app_typography.dart';
import '../../../shared/components/accessible_tab_strip.dart';

class DeveloperPortalScreen extends StatefulWidget {
  const DeveloperPortalScreen({super.key});

  @override
  State<DeveloperPortalScreen> createState() => _DeveloperPortalScreenState();
}

class _DeveloperPortalScreenState extends State<DeveloperPortalScreen> with SingleTickerProviderStateMixin {
  final DeveloperApi _api = DeveloperApi();
  List<ApiKeyModel> _apiKeys = [];
  List<WebhookEndpointModel> _webhooks = [];
  List<WebhookDeliveryLogModel> _selectedLogs = [];
  String? _activeWebhookIdForLogs;
  bool _isLoading = true;
  late TabController _tabController;

  @override
  void initState() {
    super.initState();
    _tabController = TabController(length: 2, vsync: this);
    _loadDeveloperData();
  }

  @override
  void dispose() {
    _tabController.dispose();
    super.dispose();
  }

  Future<void> _loadDeveloperData() async {
    setState(() => _isLoading = true);
    final keys = await _api.apiKeys.getApiKeys();
    final whs = await _api.webhooks.getWebhooks();
    if (mounted) {
      setState(() {
        _apiKeys = keys;
        _webhooks = whs;
        _isLoading = false;
      });
      if (whs.isNotEmpty && _activeWebhookIdForLogs == null) {
        _loadLogs(whs.first.id);
      }
    }
  }

  Future<void> _loadLogs(String webhookId) async {
    final logs = await _api.webhooks.getWebhookDeliveryLogs(webhookId);
    if (mounted) {
      setState(() {
        _activeWebhookIdForLogs = webhookId;
        _selectedLogs = logs;
      });
    }
  }

  Future<void> _createApiKeyDialog() async {
    final nameCtrl = TextEditingController(text: 'Custom Integration Key');
    final selectedScopes = <String>{'orders:read', 'shipping:dispatch'};

    final created = await showDialog<Map<String, dynamic>>(
      context: context,
      builder: (ctx) {
        return StatefulBuilder(
          builder: (ctx, setDialogState) {
            final allScopes = ['orders:read', 'orders:write', 'shipping:dispatch', 'shipping:telemetry', 'nfe:emit', 'stock:read', 'stock:sync'];

            return AlertDialog(
              backgroundColor: AppColors.surface,
              title: const Text('Generate New API Key'),
              content: SizedBox(
                width: 480,
                child: Column(
                  mainAxisSize: MainAxisSize.min,
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    TextField(
                      controller: nameCtrl,
                      decoration: const InputDecoration(labelText: 'Key Label / Identifier'),
                    ),
                    const SizedBox(height: 16),
                    Text('Granted Scopes', style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold)),
                    const SizedBox(height: 8),
                    Wrap(
                      spacing: 8,
                      runSpacing: 8,
                      children: allScopes.map((scope) {
                        final isSel = selectedScopes.contains(scope);
                        return FilterChip(
                          label: Text(scope, style: const TextStyle(fontSize: 11)),
                          selected: isSel,
                          onSelected: (val) {
                            setDialogState(() {
                              if (val) {
                                selectedScopes.add(scope);
                              } else {
                                selectedScopes.remove(scope);
                              }
                            });
                          },
                        );
                      }).toList(),
                    ),
                  ],
                ),
              ),
              actions: [
                TextButton(
                  onPressed: () => Navigator.pop(ctx),
                  child: const Text('Cancel'),
                ),
                ElevatedButton(
                  style: ElevatedButton.styleFrom(backgroundColor: AppColors.primary),
                  onPressed: () async {
                    final res = await _api.apiKeys.createApiKey(nameCtrl.text.trim(), selectedScopes.toList());
                    if (ctx.mounted) Navigator.pop(ctx, res);
                  },
                  child: const Text('Generate Secret Key'),
                ),
              ],
            );
          },
        );
      },
    );

    if (created != null && mounted) {
      final rawSecret = created['rawSecret'] as String;
      _loadDeveloperData();
      showDialog(
        context: context,
        builder: (ctx) => AlertDialog(
          backgroundColor: AppColors.surface,
          title: const Row(
            children: [
              Icon(Icons.vpn_key, color: AppColors.success),
              SizedBox(width: 8),
              Text('API Key Generated'),
            ],
          ),
          content: Column(
            mainAxisSize: MainAxisSize.min,
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              const Text('Please copy your secret key now. You will not be able to view it again!'),
              const SizedBox(height: 14),
              Container(
                padding: const EdgeInsets.all(12),
                decoration: BoxDecoration(
                  color: AppColors.surfaceOverlay,
                  borderRadius: BorderRadius.circular(8),
                  border: Border.all(color: AppColors.border),
                ),
                child: Row(
                  children: [
                    Expanded(child: SelectableText(rawSecret, style: const TextStyle(fontFamily: 'monospace', fontSize: 13))),
                    IconButton(
                      icon: const Icon(Icons.copy, size: 18),
                      tooltip: 'Copy to clipboard',
                      onPressed: () {
                        Clipboard.setData(ClipboardData(text: rawSecret));
                        ScaffoldMessenger.of(context).showSnackBar(
                          const SnackBar(content: Text('Secret key copied to clipboard!')),
                        );
                      },
                    ),
                  ],
                ),
              ),
            ],
          ),
          actions: [
            ElevatedButton(
              onPressed: () => Navigator.pop(ctx),
              child: const Text('I Have Saved It Safely'),
            ),
          ],
        ),
      );
    }
  }

  Future<void> _revokeKey(String id) async {
    final success = await _api.apiKeys.revokeApiKey(id);
    if (success && mounted) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('API Key revoked.')),
      );
      _loadDeveloperData();
    }
  }

  Future<void> _testWebhook(String id) async {
    final log = await _api.webhooks.testWebhook(id, 'shipment.delivered');
    if (log != null && mounted) {
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          backgroundColor: AppColors.success,
          content: Text('Test event dispatched! Status: ${log.statusCode} (${log.durationMs}ms)'),
        ),
      );
      _loadLogs(id);
    }
  }

  @override
  Widget build(BuildContext context) {
    final isDark = AppColors.isDark;

    return Scaffold(
      backgroundColor: AppColors.background,
      body: _isLoading
          ? const Center(child: CircularProgressIndicator(color: AppColors.primary))
          : Padding(
              padding: const EdgeInsets.all(24),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  _buildHeader(isDark),
                  const SizedBox(height: 18),
                  _buildTabs(isDark),
                  const SizedBox(height: 16),
                  Expanded(
                    child: TabBarView(
                      controller: _tabController,
                      children: [
                        _buildApiKeysTab(isDark),
                        _buildWebhooksTab(isDark),
                      ],
                    ),
                  ),
                ],
              ),
            ),
    );
  }

  Widget _buildHeader(bool isDark) {
    return Row(
      mainAxisAlignment: MainAxisAlignment.spaceBetween,
      children: [
        Expanded(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Row(
                children: [
                  Icon(Icons.terminal, color: AppColors.primary, size: 26),
                  const SizedBox(width: 8),
                  Text('Developer Platform', style: AppTypography.h2),
                  const SizedBox(width: 10),
                  Container(
                    padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
                    decoration: BoxDecoration(
                      color: AppColors.success.withValues(alpha: 0.15),
                      borderRadius: BorderRadius.circular(6),
                      border: Border.all(color: AppColors.success.withValues(alpha: 0.4)),
                    ),
                    child: const Text(
                      'HMAC-SHA256 SIGNED',
                      style: TextStyle(fontSize: 10, fontWeight: FontWeight.bold, color: AppColors.success),
                    ),
                  ),
                ],
              ),
              const SizedBox(height: 4),
              Text(
                'Manage merchant API keys, configure outbound webhooks, and inspect delivery telemetry.',
                style: AppTypography.bodySmall,
                overflow: TextOverflow.ellipsis,
              ),
            ],
          ),
        ),
        Row(
          children: [
            ElevatedButton.icon(
              icon: const Icon(Icons.add, size: 16),
              label: const Text('Create API Key'),
              style: ElevatedButton.styleFrom(backgroundColor: AppColors.primary),
              onPressed: _createApiKeyDialog,
            ),
            const SizedBox(width: 8),
            IconButton(
              icon: const Icon(Icons.refresh),
              tooltip: 'Refresh',
              onPressed: _loadDeveloperData,
            ),
          ],
        ),
      ],
    );
  }

  Widget _buildTabs(bool isDark) {
    return AccessibleTabStrip(
      controller: _tabController,
      tabs: const [
        AccessibleTabItem(icon: Icons.vpn_key_outlined, label: 'API Keys & Access Scopes'),
        AccessibleTabItem(icon: Icons.webhook, label: 'Webhooks & Outbox Deliveries'),
      ],
    );
  }

  Widget _buildApiKeysTab(bool isDark) {
    if (_apiKeys.isEmpty) {
      return Center(
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            Icon(Icons.key_off, size: 48, color: AppColors.textMuted),
            const SizedBox(height: 12),
            Text('No API Keys Active', style: AppTypography.h3),
            const SizedBox(height: 6),
            Text('Generate your first scoped API key to authenticate external systems.', style: AppTypography.caption),
          ],
        ),
      );
    }

    return ListView.separated(
      itemCount: _apiKeys.length,
      separatorBuilder: (context, index) => const SizedBox(height: 12),
      itemBuilder: (context, idx) {
        final key = _apiKeys[idx];
        return Container(
          padding: const EdgeInsets.all(18),
          decoration: BoxDecoration(
            color: AppColors.surface,
            borderRadius: BorderRadius.circular(12),
            border: Border.all(color: AppColors.border),
          ),
          child: Row(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Container(
                width: 42,
                height: 42,
                decoration: BoxDecoration(
                  color: key.isActive ? AppColors.success.withValues(alpha: 0.15) : AppColors.error.withValues(alpha: 0.15),
                  borderRadius: BorderRadius.circular(8),
                ),
                child: Icon(Icons.key, color: key.isActive ? AppColors.success : AppColors.error, size: 20),
              ),
              const SizedBox(width: 14),
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Row(
                      children: [
                        Text(key.name, style: AppTypography.h3.copyWith(fontSize: 15)),
                        const SizedBox(width: 8),
                        Container(
                          padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 2),
                          decoration: BoxDecoration(
                            color: key.isActive ? AppColors.success.withValues(alpha: 0.15) : AppColors.error.withValues(alpha: 0.15),
                            borderRadius: BorderRadius.circular(4),
                          ),
                          child: Text(
                            key.isActive ? 'ACTIVE' : 'REVOKED',
                            style: TextStyle(
                              fontSize: 10,
                              fontWeight: FontWeight.bold,
                              color: key.isActive ? AppColors.success : AppColors.error,
                            ),
                          ),
                        ),
                      ],
                    ),
                    const SizedBox(height: 4),
                    SelectableText(key.keyMasked, style: const TextStyle(fontFamily: 'monospace', fontSize: 13, color: AppColors.primary)),
                    const SizedBox(height: 8),
                    Wrap(
                      spacing: 6,
                      runSpacing: 6,
                      children: key.scopes.map((s) => Container(
                        padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 2),
                        decoration: BoxDecoration(
                          color: AppColors.surfaceOverlay,
                          borderRadius: BorderRadius.circular(4),
                          border: Border.all(color: AppColors.border),
                        ),
                        child: Text(s, style: AppTypography.caption.copyWith(fontSize: 10)),
                      )).toList(),
                    ),
                  ],
                ),
              ),
              if (key.isActive)
                IconButton(
                  icon: const Icon(Icons.delete_outline, color: AppColors.error, size: 20),
                  tooltip: 'Revoke Key',
                  onPressed: () => _revokeKey(key.id),
                ),
            ],
          ),
        );
      },
    );
  }

  Widget _buildWebhooksTab(bool isDark) {
    if (_webhooks.isEmpty) {
      return Center(
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            Icon(Icons.webhook, size: 48, color: AppColors.textMuted),
            const SizedBox(height: 12),
            Text('No Webhooks Registered', style: AppTypography.h3),
            const SizedBox(height: 6),
            Text('Configure an HTTPS webhook URL to receive real-time dispatch and delivery events.', style: AppTypography.caption),
          ],
        ),
      );
    }

    final activeWh = _webhooks.firstWhere(
      (w) => w.id == _activeWebhookIdForLogs,
      orElse: () => _webhooks.first,
    );

    return Row(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        // Left Column: Webhooks list
        Expanded(
          flex: 5,
          child: ListView.separated(
            itemCount: _webhooks.length,
            separatorBuilder: (context, index) => const SizedBox(height: 12),
            itemBuilder: (context, idx) {
              final wh = _webhooks[idx];
              final isSel = wh.id == activeWh.id;

              return InkWell(
                onTap: () => _loadLogs(wh.id),
                borderRadius: BorderRadius.circular(12),
                child: Container(
                  padding: const EdgeInsets.all(16),
                  decoration: BoxDecoration(
                    color: AppColors.surface,
                    borderRadius: BorderRadius.circular(12),
                    border: Border.all(
                      color: isSel ? AppColors.primary : AppColors.border,
                      width: isSel ? 2 : 1,
                    ),
                  ),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Row(
                        mainAxisAlignment: MainAxisAlignment.spaceBetween,
                        children: [
                          Row(
                            children: [
                              const Icon(Icons.webhook, color: AppColors.primary, size: 18),
                              const SizedBox(width: 8),
                              Text('Endpoint #${wh.id}', style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold)),
                            ],
                          ),
                          OutlinedButton.icon(
                            icon: const Icon(Icons.send, size: 13),
                            label: const Text('Test Ping', style: TextStyle(fontSize: 11)),
                            style: OutlinedButton.styleFrom(
                              visualDensity: VisualDensity.compact,
                              padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 4),
                            ),
                            onPressed: () => _testWebhook(wh.id),
                          ),
                        ],
                      ),
                      const SizedBox(height: 8),
                      SelectableText(wh.url, style: const TextStyle(fontFamily: 'monospace', fontSize: 12)),
                      const SizedBox(height: 8),
                      Text('Signing Secret: ${wh.secret}', style: AppTypography.caption.copyWith(color: AppColors.textMuted, fontSize: 11)),
                      const SizedBox(height: 8),
                      Wrap(
                        spacing: 4,
                        runSpacing: 4,
                        children: wh.subscribedEvents.map((e) => Container(
                          padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 2),
                          decoration: BoxDecoration(
                            color: AppColors.primary.withValues(alpha: 0.1),
                            borderRadius: BorderRadius.circular(4),
                          ),
                          child: Text(e, style: const TextStyle(fontSize: 9, color: AppColors.primary, fontWeight: FontWeight.bold)),
                        )).toList(),
                      ),
                    ],
                  ),
                ),
              );
            },
          ),
        ),
        const SizedBox(width: 18),
        // Right Column: Delivery logs
        Expanded(
          flex: 6,
          child: Container(
            padding: const EdgeInsets.all(18),
            decoration: BoxDecoration(
              color: AppColors.surface,
              borderRadius: BorderRadius.circular(14),
              border: Border.all(color: AppColors.border),
            ),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Row(
                  mainAxisAlignment: MainAxisAlignment.spaceBetween,
                  children: [
                    Text('Delivery Outbox Telemetry', style: AppTypography.h3.copyWith(fontSize: 15)),
                    Text('${_selectedLogs.length} Events Logged', style: AppTypography.caption.copyWith(color: AppColors.textMuted)),
                  ],
                ),
                const SizedBox(height: 12),
                const Divider(),
                const SizedBox(height: 8),
                Expanded(
                  child: _selectedLogs.isEmpty
                      ? const Center(child: Text('No delivery events sent yet.'))
                      : ListView.separated(
                          itemCount: _selectedLogs.length,
                          separatorBuilder: (context, index) => const SizedBox(height: 10),
                          itemBuilder: (context, idx) {
                            final log = _selectedLogs[idx];
                            return Container(
                              padding: const EdgeInsets.all(12),
                              decoration: BoxDecoration(
                                color: AppColors.surfaceOverlay,
                                borderRadius: BorderRadius.circular(8),
                                border: Border.all(color: AppColors.border),
                              ),
                              child: Column(
                                crossAxisAlignment: CrossAxisAlignment.start,
                                children: [
                                  Row(
                                    mainAxisAlignment: MainAxisAlignment.spaceBetween,
                                    children: [
                                      Row(
                                        children: [
                                          Container(
                                            padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 2),
                                            decoration: BoxDecoration(
                                              color: log.statusCode == 200 ? AppColors.success : AppColors.error,
                                              borderRadius: BorderRadius.circular(4),
                                            ),
                                            child: Text(
                                              '${log.statusCode} OK',
                                              style: const TextStyle(fontSize: 10, color: Colors.white, fontWeight: FontWeight.bold),
                                            ),
                                          ),
                                          const SizedBox(width: 8),
                                          Text(log.event, style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 12)),
                                        ],
                                      ),
                                      Text('${log.durationMs}ms', style: AppTypography.caption.copyWith(color: AppColors.textMuted)),
                                    ],
                                  ),
                                  const SizedBox(height: 6),
                                  SelectableText(
                                    log.payloadJson,
                                    style: TextStyle(fontFamily: 'monospace', fontSize: 11, color: AppColors.textMuted),
                                    maxLines: 2,
                                  ),
                                  const SizedBox(height: 4),
                                  Text(
                                    'Signature: ${log.signatureSha256.substring(0, 24)}...',
                                    style: AppTypography.caption.copyWith(fontSize: 10, color: AppColors.primary),
                                  ),
                                ],
                              ),
                            );
                          },
                        ),
                ),
              ],
            ),
          ),
        ),
      ],
    );
  }
}
