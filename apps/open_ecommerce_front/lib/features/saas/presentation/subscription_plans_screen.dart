import 'package:flutter/material.dart';
import '../../../core/models/saas_models.dart';
import 'package:open_ecommerce_front/domains/saas/data/saas_api.dart';
import 'package:open_ecommerce_front/domains/administration/application/tenant_controller.dart';
import '../../../core/theme/app_colors.dart';
import '../../../core/theme/app_typography.dart';

class SubscriptionPlansScreen extends StatefulWidget {
  const SubscriptionPlansScreen({super.key});

  @override
  State<SubscriptionPlansScreen> createState() => _SubscriptionPlansScreenState();
}

class _SubscriptionPlansScreenState extends State<SubscriptionPlansScreen> {
  final SaasApi _api = SaasApi();
  SaasSubscriptionModel? _subscription;
  List<SaasPlanModel> _plans = [];
  bool _isLoading = true;

  @override
  void initState() {
    super.initState();
    _loadSubscriptionData();
    TenantController.instance.addListener(_onTenantChanged);
  }

  @override
  void dispose() {
    TenantController.instance.removeListener(_onTenantChanged);
    super.dispose();
  }

  void _onTenantChanged() {
    if (mounted) _loadSubscriptionData();
  }

  Future<void> _loadSubscriptionData() async {
    setState(() => _isLoading = true);
    final sub = await _api.subscriptions.getSubscriptionStatus();
    final plans = await _api.subscriptions.getSaasPlans();
    if (mounted) {
      setState(() {
        _subscription = sub;
        _plans = plans;
        _isLoading = false;
      });
    }
  }

  Future<void> _upgradePlan(int tier) async {
    setState(() => _isLoading = true);
    final updated = await _api.subscriptions.upgradeSaasPlan(tier);
    if (updated != null && mounted) {
      setState(() => _subscription = updated);
      TenantController.instance.updateCurrentTenantLocally(updated.tenant);
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          backgroundColor: AppColors.success,
          content: Text('Plan successfully updated to ${updated.plan.name}!'),
        ),
      );
    } else {
      if (mounted) {
        setState(() => _isLoading = false);
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(
            backgroundColor: AppColors.error,
            content: Text('Failed to update subscription plan.'),
          ),
        );
      }
    }
  }

  String _formatBrl(double val) {
    return 'R\$ ${val.toStringAsFixed(2).replaceAll('.', ',')}';
  }

  @override
  Widget build(BuildContext context) {
    final isDark = AppColors.isDark;

    return Scaffold(
      backgroundColor: AppColors.background,
      body: _isLoading
          ? const Center(child: CircularProgressIndicator(color: AppColors.primary))
          : RefreshIndicator(
              onRefresh: _loadSubscriptionData,
              color: AppColors.primary,
              child: SingleChildScrollView(
                physics: const AlwaysScrollableScrollPhysics(),
                padding: const EdgeInsets.all(24),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    _buildHeader(isDark),
                    const SizedBox(height: 20),
                    if (_subscription != null) ...[
                      _buildUsageMetricsSection(isDark),
                      const SizedBox(height: 28),
                    ],
                    Text('Available Subscription Tiers', style: AppTypography.h3),
                    const SizedBox(height: 6),
                    Text(
                      'Scale your logistics volume, regional hubs, and tactical telemetry capabilities.',
                      style: AppTypography.caption.copyWith(color: AppColors.textMuted),
                    ),
                    const SizedBox(height: 16),
                    _buildPlansGrid(isDark),
                  ],
                ),
              ),
            ),
    );
  }

  Widget _buildHeader(bool isDark) {
    final tenant = TenantController.instance.currentTenant;

    return Row(
      mainAxisAlignment: MainAxisAlignment.spaceBetween,
      children: [
        Expanded(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Row(
                children: [
                  Icon(Icons.workspace_premium, color: AppColors.primary, size: 26),
                  const SizedBox(width: 8),
                  Text('SaaS Subscriptions & Quotas', style: AppTypography.h2),
                  const SizedBox(width: 10),
                  Container(
                    padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
                    decoration: BoxDecoration(
                      color: AppColors.primary.withValues(alpha: 0.15),
                      borderRadius: BorderRadius.circular(6),
                      border: Border.all(color: AppColors.primary.withValues(alpha: 0.4)),
                    ),
                    child: Text(
                      tenant.tierName.toUpperCase(),
                      style: const TextStyle(
                        fontSize: 10,
                        fontWeight: FontWeight.bold,
                        color: AppColors.primary,
                      ),
                    ),
                  ),
                ],
              ),
              const SizedBox(height: 4),
              Text(
                'Merchant: ${tenant.name} • Contact: ${tenant.contactEmail}',
                style: AppTypography.bodySmall,
                overflow: TextOverflow.ellipsis,
              ),
            ],
          ),
        ),
        IconButton(
          icon: const Icon(Icons.refresh),
          tooltip: 'Refresh Billing Status',
          onPressed: _loadSubscriptionData,
        ),
      ],
    );
  }

  Widget _buildUsageMetricsSection(bool isDark) {
    final sub = _subscription!;
    final plan = sub.plan;

    final shipmentsRatio = plan.maxShipments > 0 ? (sub.currentMonthShipments / plan.maxShipments).clamp(0.0, 1.0) : 0.0;
    final hubsRatio = plan.maxHubs > 0 ? (sub.activeHubsCount / plan.maxHubs).clamp(0.0, 1.0) : 0.0;

    return Container(
      padding: const EdgeInsets.all(20),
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
              Text('Monthly Metered Consumption', style: AppTypography.h3.copyWith(fontSize: 16)),
              Text(
                'Current MRR: ${_formatBrl(sub.monthlyRecurringRevenueBrl)}/mo',
                style: AppTypography.caption.copyWith(color: AppColors.primary, fontWeight: FontWeight.bold),
              ),
            ],
          ),
          const SizedBox(height: 16),
          LayoutBuilder(
            builder: (context, constraints) {
              final isMobile = constraints.maxWidth < 650;
              return Wrap(
                spacing: 16,
                runSpacing: 16,
                children: [
                  SizedBox(
                    width: isMobile ? constraints.maxWidth : (constraints.maxWidth - 16) / 2,
                    child: _buildQuotaProgress(
                      'Shipments Dispatched',
                      '${sub.currentMonthShipments} / ${plan.maxShipments} parcels',
                      shipmentsRatio,
                      Icons.local_shipping_outlined,
                      AppColors.primary,
                    ),
                  ),
                  SizedBox(
                    width: isMobile ? constraints.maxWidth : (constraints.maxWidth - 16) / 2,
                    child: _buildQuotaProgress(
                      'Active Logistics Hubs',
                      '${sub.activeHubsCount} / ${plan.maxHubs} distribution centers',
                      hubsRatio,
                      Icons.warehouse_outlined,
                      AppColors.success,
                    ),
                  ),
                  SizedBox(
                    width: isMobile ? constraints.maxWidth : (constraints.maxWidth - 16) / 2,
                    child: _buildStatTile(
                      'NF-e Invoices Emitted',
                      '${sub.currentMonthInvoices} documents',
                      Icons.receipt_long_outlined,
                      const Color(0xFF6366F1),
                    ),
                  ),
                  SizedBox(
                    width: isMobile ? constraints.maxWidth : (constraints.maxWidth - 16) / 2,
                    child: _buildStatTile(
                      'API Requests Handled',
                      '${sub.totalApiRequests} requests',
                      Icons.code,
                      AppColors.warning,
                    ),
                  ),
                ],
              );
            },
          ),
        ],
      ),
    );
  }

  Widget _buildQuotaProgress(String title, String subtitle, double progress, IconData icon, Color color) {
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Row(
          mainAxisAlignment: MainAxisAlignment.spaceBetween,
          children: [
            Row(
              children: [
                Icon(icon, size: 16, color: color),
                const SizedBox(width: 6),
                Text(title, style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold)),
              ],
            ),
            Text(subtitle, style: AppTypography.caption.copyWith(color: AppColors.textMuted)),
          ],
        ),
        const SizedBox(height: 8),
        LinearProgressIndicator(
          value: progress,
          backgroundColor: AppColors.surfaceOverlay,
          valueColor: AlwaysStoppedAnimation<Color>(color),
          borderRadius: BorderRadius.circular(4),
          minHeight: 8,
        ),
      ],
    );
  }

  Widget _buildStatTile(String title, String value, IconData icon, Color color) {
    return Row(
      children: [
        Container(
          width: 38,
          height: 38,
          decoration: BoxDecoration(
            color: color.withValues(alpha: 0.15),
            borderRadius: BorderRadius.circular(8),
          ),
          child: Icon(icon, size: 18, color: color),
        ),
        const SizedBox(width: 10),
        Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text(title, style: AppTypography.caption.copyWith(color: AppColors.textMuted)),
            const SizedBox(height: 2),
            Text(value, style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold)),
          ],
        ),
      ],
    );
  }

  Widget _buildPlansGrid(bool isDark) {
    final currentTier = _subscription?.plan.tier ?? TenantController.instance.currentTenant.planTier;

    return LayoutBuilder(
      builder: (context, constraints) {
        final isMobile = constraints.maxWidth < 800;
        final cardWidth = isMobile ? constraints.maxWidth : (constraints.maxWidth - 32) / 3;

        return Wrap(
          spacing: 16,
          runSpacing: 16,
          children: _plans.map((p) {
            final isCurrent = p.tier == currentTier;
            return Container(
              width: cardWidth,
              padding: const EdgeInsets.all(22),
              decoration: BoxDecoration(
                color: AppColors.surface,
                borderRadius: BorderRadius.circular(14),
                border: Border.all(
                  color: isCurrent ? AppColors.primary : AppColors.border,
                  width: isCurrent ? 2 : 1,
                ),
                boxShadow: isCurrent
                    ? [BoxShadow(color: AppColors.primary.withValues(alpha: 0.15), blurRadius: 12)]
                    : null,
              ),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Row(
                    mainAxisAlignment: MainAxisAlignment.spaceBetween,
                    children: [
                      Text(p.name, style: AppTypography.h3.copyWith(fontSize: 17)),
                      if (isCurrent)
                        Container(
                          padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
                          decoration: BoxDecoration(
                            color: AppColors.primary,
                            borderRadius: BorderRadius.circular(6),
                          ),
                          child: const Text(
                            'CURRENT',
                            style: TextStyle(fontSize: 10, fontWeight: FontWeight.bold, color: Colors.white),
                          ),
                        ),
                    ],
                  ),
                  const SizedBox(height: 12),
                  Row(
                    crossAxisAlignment: CrossAxisAlignment.baseline,
                    textBaseline: TextBaseline.alphabetic,
                    children: [
                      Text(_formatBrl(p.monthlyPriceBrl), style: AppTypography.h2.copyWith(fontSize: 24, color: AppColors.primary)),
                      const SizedBox(width: 4),
                      Text('/month', style: AppTypography.caption.copyWith(color: AppColors.textMuted)),
                    ],
                  ),
                  const SizedBox(height: 16),
                  const Divider(),
                  const SizedBox(height: 12),
                  ...p.highlightFeatures.map((f) => Padding(
                        padding: const EdgeInsets.only(bottom: 8),
                        child: Row(
                          children: [
                            const Icon(Icons.check_circle, size: 15, color: AppColors.success),
                            const SizedBox(width: 8),
                            Expanded(child: Text(f, style: AppTypography.caption)),
                          ],
                        ),
                      )),
                  const SizedBox(height: 20),
                  SizedBox(
                    width: double.infinity,
                    child: ElevatedButton(
                      style: ElevatedButton.styleFrom(
                        backgroundColor: isCurrent ? AppColors.surfaceOverlay : AppColors.primary,
                        foregroundColor: isCurrent ? AppColors.textMuted : Colors.white,
                        padding: const EdgeInsets.symmetric(vertical: 12),
                      ),
                      onPressed: isCurrent ? null : () => _upgradePlan(p.tier),
                      child: Text(isCurrent ? 'Active Plan' : 'Select ${p.name}'),
                    ),
                  ),
                ],
              ),
            );
          }).toList(),
        );
      },
    );
  }
}
