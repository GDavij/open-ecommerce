import 'package:open_ecommerce_front/domains/administration/data/services/database_api.dart';
import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:intl/intl.dart';
import '../../../core/models/invoice_model.dart';
import '../../../core/models/tax_rate_model.dart';
import 'package:open_ecommerce_front/domains/invoicing/data/invoicing_api.dart';
import '../../../core/theme/app_colors.dart';
import '../../../core/theme/app_typography.dart';
import '../../../shared/components/accessible_tab_strip.dart';
import '../../../shared/components/status_badge.dart';
import '../../../shared/components/fiscal_audit_dialog.dart';
import '../../../shared/components/simulate_fiscal_dialog.dart';

class InvoicesScreen extends StatefulWidget {
  const InvoicesScreen({super.key});

  @override
  State<InvoicesScreen> createState() => _InvoicesScreenState();
}

class _InvoicesScreenState extends State<InvoicesScreen> with SingleTickerProviderStateMixin {
  final InvoicingApi _api = InvoicingApi();
  late TabController _tabController;

  List<InvoiceModel> _invoices = [];
  List<StateTaxRateModel> _taxRates = [];
  bool _isLoadingInvoices = true;
  bool _isLoadingTaxRates = true;
  bool _isSyncing = false;
  InvoiceModel? _selectedInvoice;
  final NumberFormat _currencyFormat = NumberFormat.currency(locale: 'pt_BR', symbol: 'R\$');

  @override
  void initState() {
    super.initState();
    _tabController = TabController(length: 2, vsync: this);
    _loadInvoices();
    _loadTaxRates();
  }

  @override
  void dispose() {
    _tabController.dispose();
    super.dispose();
  }

  Future<void> _loadInvoices() async {
    setState(() => _isLoadingInvoices = true);
    final data = await _api.invoices.getInvoices();
    if (mounted) {
      setState(() {
        _invoices = data;
        _isLoadingInvoices = false;
        if (_invoices.isNotEmpty) {
          _selectedInvoice = _invoices.first;
        }
      });
    }
  }

  Future<void> _loadTaxRates() async {
    setState(() => _isLoadingTaxRates = true);
    final data = await _api.taxRates.getTaxRates(year: 2026);
    if (mounted) {
      setState(() {
        _taxRates = data;
        _isLoadingTaxRates = false;
      });
    }
  }

  Future<void> _syncTaxRates() async {
    setState(() => _isSyncing = true);
    final updatedRates = await _api.taxRates.syncAnnualTaxRates(2026);
    if (mounted) {
      setState(() {
        _taxRates = updatedRates;
        _isSyncing = false;
      });
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(
          backgroundColor: AppColors.success,
          content: Text(
            'Brazilian State Tax Rates synchronized successfully for fiscal year 2026!',
            style: TextStyle(color: Colors.white, fontWeight: FontWeight.w600),
          ),
        ),
      );
    }
  }

  void _copyAccessKey(String accessKey) {
    Clipboard.setData(ClipboardData(text: accessKey));
    ScaffoldMessenger.of(context).showSnackBar(
      const SnackBar(
        content: Text('44-digit NF-e Access Key copied to clipboard!'),
        duration: Duration(seconds: 2),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.all(28.0),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          // Header Row
          Wrap(
            alignment: WrapAlignment.spaceBetween,
            crossAxisAlignment: WrapCrossAlignment.center,
            spacing: 16,
            runSpacing: 12,
            children: [
              Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text('Brazilian Fiscal & Tax Engine', style: AppTypography.h1),
                  const SizedBox(height: 4),
                  Text(
                    'Electronic Invoicing (NF-e Modelo 55), ICMS/DIFAL/PIS/COFINS calculations, and annual SEFAZ rate schedules.',
                    style: AppTypography.bodyMedium,
                  ),
                ],
              ),
              Wrap(
                crossAxisAlignment: WrapCrossAlignment.center,
                spacing: 12,
                runSpacing: 8,
                children: [
                  ConstrainedBox(
                    constraints: const BoxConstraints(maxWidth: 480),
                    child: AccessibleTabStrip(
                      controller: _tabController,
                      tabs: const [
                        AccessibleTabItem(
                          icon: Icons.receipt_long_outlined,
                          label: 'NF-e Invoices (SEFAZ)',
                        ),
                        AccessibleTabItem(
                          icon: Icons.percent_rounded,
                          label: 'Annual State Tax Rates (2026)',
                        ),
                      ],
                    ),
                  ),
                  ElevatedButton.icon(
                    onPressed: () => SimulateFiscalDialog.show(
                      context,
                      _api,
                      onInvoiceGenerated: _loadInvoices,
                    ),
                    icon: const Icon(Icons.verified_outlined, size: 16),
                    label: const Text('Fiscal Compliance Engine (SEFAZ)'),
                    style: ElevatedButton.styleFrom(
                      backgroundColor: AppColors.primary,
                      foregroundColor: Colors.white,
                      padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 10),
                    ),
                  ),
                ],
              ),
            ],
          ),

          const SizedBox(height: 20),

          // Tab View
          Expanded(
            child: TabBarView(
              controller: _tabController,
              children: [
                _buildInvoicesTabView(),
                _buildTaxRatesTabView(),
              ],
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildInvoicesTabView() {
    if (_isLoadingInvoices) {
      return const Center(child: CircularProgressIndicator(color: AppColors.primary));
    }

    if (_invoices.isEmpty) {
      return Center(
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            Icon(Icons.cloud_queue, size: 56, color: AppColors.textMuted),
            const SizedBox(height: 16),
            Text(
              'No Fiscal Invoices in Enterprise Database',
              style: AppTypography.h3,
            ),
            const SizedBox(height: 8),
            Text(
              'The fiscal repository is empty. Seed realistic SP, RJ, and MG enterprise invoices to inspect SEFAZ clearances and tax breakdowns.',
              style: AppTypography.bodyMedium,
              textAlign: TextAlign.center,
            ),
            const SizedBox(height: 20),
            ElevatedButton.icon(
              style: ElevatedButton.styleFrom(
                backgroundColor: AppColors.primary,
                foregroundColor: Colors.white,
                padding: const EdgeInsets.symmetric(horizontal: 20, vertical: 14),
                shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(8)),
              ),
              icon: const Icon(Icons.dataset_linked, size: 18),
              label: const Text('Seed Enterprise Data'),
              onPressed: () async {
                setState(() => _isLoadingInvoices = true);
                final ok = await DatabaseApi(transport: _api.transport).seedEnterpriseData();
                await _loadInvoices();
                if (!mounted) return;
                ScaffoldMessenger.of(context).showSnackBar(
                  SnackBar(
                    content: Text(ok ? 'Enterprise data seeded successfully into PostgreSQL!' : 'Failed to seed data.'),
                    backgroundColor: ok ? AppColors.success : AppColors.error,
                  ),
                );
              },
            ),
          ],
        ),
      );
    }

    final isDesktop = MediaQuery.of(context).size.width >= 1000;

    return isDesktop
        ? Row(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              // Invoices list table
              Expanded(
                flex: 5,
                child: _buildInvoicesList(),
              ),
              const SizedBox(width: 20),
              // Detailed Invoice & Tax Breakdown
              Expanded(
                flex: 5,
                child: _buildInvoiceDetail(),
              ),
            ],
          )
        : SingleChildScrollView(
            child: Column(
              children: [
                _buildInvoicesList(),
                const SizedBox(height: 20),
                if (_selectedInvoice != null) _buildInvoiceDetail(),
              ],
            ),
          );
  }

  Widget _buildInvoicesList() {
    return Container(
      decoration: BoxDecoration(
        color: AppColors.surface,
        borderRadius: BorderRadius.circular(12),
        border: Border.all(color: AppColors.border),
      ),
      child: ListView.separated(
        shrinkWrap: true,
        physics: const ClampingScrollPhysics(),
        itemCount: _invoices.length,
        separatorBuilder: (_, _) => Divider(color: AppColors.border, height: 1),
        itemBuilder: (context, index) {
          final invoice = _invoices[index];
          final isSelected = _selectedInvoice?.id == invoice.id;

          return InkWell(
            onTap: () => setState(() => _selectedInvoice = invoice),
            borderRadius: BorderRadius.circular(index == 0 ? 12 : 0),
            child: Container(
              padding: const EdgeInsets.symmetric(horizontal: 18, vertical: 16),
              color: isSelected ? AppColors.surfaceElevated : Colors.transparent,
              child: Row(
                children: [
                  Container(
                    width: 38,
                    height: 38,
                    decoration: BoxDecoration(
                      color: AppColors.surfaceOverlay,
                      borderRadius: BorderRadius.circular(8),
                      border: Border.all(color: isSelected ? AppColors.primary : AppColors.border),
                    ),
                    child: Icon(Icons.receipt_long_outlined, color: AppColors.textSecondary, size: 20),
                  ),
                  const SizedBox(width: 16),
                  Expanded(
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Wrap(
                          crossAxisAlignment: WrapCrossAlignment.center,
                          spacing: 10,
                          children: [
                            Text(
                              'NF-e #${invoice.number.toString().padLeft(6, '0')}',
                              style: AppTypography.mono.copyWith(fontWeight: FontWeight.bold, fontSize: 14),
                            ),
                            StatusBadge(status: invoice.status),
                          ],
                        ),
                        const SizedBox(height: 4),
                        Text(
                          '${invoice.recipientName} • CPF/CNPJ: ${invoice.recipientTaxId}',
                          style: AppTypography.caption.copyWith(color: AppColors.textMuted),
                        ),
                      ],
                    ),
                  ),
                  Column(
                    crossAxisAlignment: CrossAxisAlignment.end,
                    children: [
                      Text(
                        _currencyFormat.format(invoice.totalAmount),
                        style: AppTypography.mono.copyWith(color: AppColors.textPrimary, fontWeight: FontWeight.bold, fontSize: 14),
                      ),
                      const SizedBox(height: 2),
                      Text(
                        'ICMS: ${_currencyFormat.format(invoice.taxBreakdown.icmsAmount)}',
                        style: AppTypography.caption.copyWith(color: AppColors.textMuted, fontSize: 11),
                      ),
                    ],
                  ),
                  const SizedBox(width: 12),
                  Icon(Icons.chevron_right, size: 18, color: AppColors.textMuted),
                ],
              ),
            ),
          );
        },
      ),
    );
  }

  Widget _buildInvoiceDetail() {
    if (_selectedInvoice == null) return const SizedBox.shrink();
    final invoice = _selectedInvoice!;
    final taxes = invoice.taxBreakdown;

    return Container(
      padding: const EdgeInsets.all(20),
      decoration: BoxDecoration(
        color: AppColors.surface,
        borderRadius: BorderRadius.circular(12),
        border: Border.all(color: AppColors.border),
      ),
      child: SingleChildScrollView(
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            // Top Bar
            Row(
              mainAxisAlignment: MainAxisAlignment.spaceBetween,
              children: [
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text('SEFAZ Document Details', style: AppTypography.h3),
                      const SizedBox(height: 2),
                      Text(
                        'Issued at: ${DateFormat('dd/MM/yyyy HH:mm').format(invoice.issuedAt)}',
                        style: AppTypography.caption.copyWith(color: AppColors.textMuted),
                      ),
                    ],
                  ),
                ),
                Wrap(
                  spacing: 8,
                  crossAxisAlignment: WrapCrossAlignment.center,
                  children: [
                    StatusBadge(status: invoice.status),
                    OutlinedButton.icon(
                      onPressed: () => FiscalAuditDialog.show(context, invoice, _api),
                      icon: Icon(Icons.auto_awesome, size: 14, color: AppColors.success),
                      label: const Text('AI Audit', style: TextStyle(fontSize: 12, color: AppColors.success)),
                      style: OutlinedButton.styleFrom(
                        side: BorderSide(color: AppColors.success),
                        padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
                      ),
                    ),
                  ],
                ),
              ],
            ),

            const SizedBox(height: 16),

            // 44-Digit Access Key Card
            Container(
              padding: const EdgeInsets.all(12),
              decoration: BoxDecoration(
                color: AppColors.voidBackground,
                borderRadius: BorderRadius.circular(8),
                border: Border.all(color: AppColors.border),
              ),
              child: Row(
                children: [
                  Icon(Icons.key_outlined, size: 18, color: AppColors.primaryHover),
                  const SizedBox(width: 10),
                  Expanded(
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Text('CHAVE DE ACESSO (44 DÍGITOS)', style: AppTypography.caption.copyWith(fontSize: 9, letterSpacing: 1.0, color: AppColors.textMuted)),
                        const SizedBox(height: 2),
                        Text(
                          invoice.accessKey,
                          style: AppTypography.mono.copyWith(fontSize: 11, color: AppColors.textPrimary, letterSpacing: 0.5),
                        ),
                      ],
                    ),
                  ),
                  IconButton(
                    icon: Icon(Icons.copy, size: 16, color: AppColors.textSecondary),
                    tooltip: 'Copy Access Key',
                    onPressed: () => _copyAccessKey(invoice.accessKey),
                  ),
                ],
              ),
            ),

            const SizedBox(height: 20),

            // Brazilian Taxes Breakdown (ICMS, DIFAL, PIS, COFINS)
            Text('Brazilian Tax Breakdown (Strategy Pattern)', style: AppTypography.bodySmall.copyWith(fontWeight: FontWeight.w600)),
            const SizedBox(height: 10),

            Container(
              padding: const EdgeInsets.all(16),
              decoration: BoxDecoration(
                color: AppColors.surfaceElevated,
                borderRadius: BorderRadius.circular(10),
                border: Border.all(color: AppColors.border),
              ),
              child: Column(
                children: [
                  _buildTaxRow('ICMS Próprio (UF Destino)', taxes.icmsAmount, '${(taxes.icmsRate * 100).toStringAsFixed(1)}%'),
                  Divider(color: AppColors.border, height: 16),
                  _buildTaxRow('DIFAL (Partilha Interestadual)', taxes.difalAmount, 'Interstate Diff'),
                  Divider(color: AppColors.border, height: 16),
                  _buildTaxRow('PIS (Programa Integração Social)', taxes.pisAmount, '${(taxes.pisRate * 100).toStringAsFixed(2)}%'),
                  Divider(color: AppColors.border, height: 16),
                  _buildTaxRow('COFINS (Financ. Seguridade)', taxes.cofinsAmount, '${(taxes.cofinsRate * 100).toStringAsFixed(2)}%'),
                  Divider(color: AppColors.border, height: 16),
                  Row(
                    mainAxisAlignment: MainAxisAlignment.spaceBetween,
                    children: [
                      Text('TOTAL TRIBUTOS FEDERAIS & ESTADUAIS', style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold, color: AppColors.primaryHover)),
                      Text(
                        _currencyFormat.format(taxes.totalTaxes),
                        style: AppTypography.mono.copyWith(fontWeight: FontWeight.bold, color: AppColors.primaryHover, fontSize: 13),
                      ),
                    ],
                  ),
                ],
              ),
            ),

            const SizedBox(height: 20),

            // Itemized Goods
            Text('Itemized Goods & Services (${invoice.items.length})', style: AppTypography.bodySmall.copyWith(fontWeight: FontWeight.w600)),
            const SizedBox(height: 10),

            Container(
              decoration: BoxDecoration(
                color: AppColors.surfaceElevated,
                borderRadius: BorderRadius.circular(10),
                border: Border.all(color: AppColors.border),
              ),
              child: Column(
                children: invoice.items.map((item) {
                  return Padding(
                    padding: const EdgeInsets.all(12),
                    child: Row(
                      children: [
                        Container(
                          width: 32,
                          height: 32,
                          decoration: BoxDecoration(
                            color: AppColors.surfaceOverlay,
                            borderRadius: BorderRadius.circular(6),
                          ),
                          child: Center(
                            child: Text(
                              '${item.quantity}x',
                              style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold, color: AppColors.primaryHover),
                            ),
                          ),
                        ),
                        const SizedBox(width: 12),
                        Expanded(
                          child: Column(
                            crossAxisAlignment: CrossAxisAlignment.start,
                            children: [
                              Text(item.description, style: AppTypography.bodySmall.copyWith(fontWeight: FontWeight.w600)),
                              Text(
                                'SKU: ${item.sku} • NCM: ${item.ncm} • CFOP: ${item.cfop}',
                                style: AppTypography.caption.copyWith(color: AppColors.textMuted, fontSize: 10),
                              ),
                            ],
                          ),
                        ),
                        Text(
                          _currencyFormat.format(item.totalPrice),
                          style: AppTypography.mono.copyWith(fontWeight: FontWeight.bold, color: AppColors.textPrimary),
                        ),
                      ],
                    ),
                  );
                }).toList(),
              ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _buildTaxRow(String label, double amount, String rateInfo) {
    return Wrap(
      alignment: WrapAlignment.spaceBetween,
      crossAxisAlignment: WrapCrossAlignment.center,
      spacing: 8,
      runSpacing: 4,
      children: [
        Wrap(
          crossAxisAlignment: WrapCrossAlignment.center,
          spacing: 8,
          children: [
            Text(label, style: AppTypography.bodySmall.copyWith(color: AppColors.textSecondary)),
            Container(
              padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 2),
              decoration: BoxDecoration(
                color: AppColors.surfaceOverlay,
                borderRadius: BorderRadius.circular(4),
              ),
              child: Text(rateInfo, style: AppTypography.caption.copyWith(fontSize: 10, color: AppColors.textMuted)),
            ),
          ],
        ),
        Text(_currencyFormat.format(amount), style: AppTypography.mono.copyWith(color: AppColors.textPrimary)),
      ],
    );
  }

  Widget _buildTaxRatesTabView() {
    if (_isLoadingTaxRates) {
      return const Center(child: CircularProgressIndicator(color: AppColors.primary));
    }

    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        // Controls Row
        Container(
          padding: const EdgeInsets.all(16),
          decoration: BoxDecoration(
            color: AppColors.surface,
            borderRadius: BorderRadius.circular(10),
            border: Border.all(color: AppColors.border),
          ),
          child: Wrap(
            alignment: WrapAlignment.spaceBetween,
            crossAxisAlignment: WrapCrossAlignment.center,
            spacing: 16,
            runSpacing: 12,
            children: [
              Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text('Annual State Tax Matrix (SEFAZ Calendar 2026)', style: AppTypography.h3),
                  const SizedBox(height: 2),
                  Text(
                    'Rates are stored in PostgreSQL and refreshed yearly via the AnnualTaxRateSyncWorker background service.',
                    style: AppTypography.bodySmall.copyWith(color: AppColors.textMuted),
                  ),
                ],
              ),
              ElevatedButton.icon(
                icon: _isSyncing
                    ? const SizedBox(width: 14, height: 14, child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white))
                    : const Icon(Icons.cloud_sync_outlined, size: 16),
                label: Text(_isSyncing ? 'Syncing...' : 'Sync Annual Tax Rates (SEFAZ Worker)'),
                style: ElevatedButton.styleFrom(
                  backgroundColor: AppColors.primary,
                  foregroundColor: Colors.white,
                ),
                onPressed: _isSyncing ? null : _syncTaxRates,
              ),
            ],
          ),
        ),

        const SizedBox(height: 16),

        // Tax Rates Table
        Expanded(
          child: Container(
            decoration: BoxDecoration(
              color: AppColors.surface,
              borderRadius: BorderRadius.circular(12),
              border: Border.all(color: AppColors.border),
            ),
            child: Column(
              children: [
                // Table Header
                Container(
                  padding: const EdgeInsets.symmetric(horizontal: 20, vertical: 12),
                  decoration: BoxDecoration(
                    color: AppColors.surfaceElevated,
                    borderRadius: BorderRadius.vertical(top: Radius.circular(12)),
                    border: Border(bottom: BorderSide(color: AppColors.border)),
                  ),
                  child: Row(
                    children: [
                      Expanded(flex: 2, child: Text('STATE (UF)', style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold))),
                      Expanded(flex: 2, child: Text('INTERNAL ICMS %', style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold))),
                      Expanded(flex: 2, child: Text('INTERSTATE ICMS %', style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold))),
                      Expanded(flex: 2, child: Text('FCP (POVERTY FUND) %', style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold))),
                      Expanded(flex: 2, child: Text('EFFECTIVE YEAR', style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold))),
                      Expanded(flex: 1, child: Text('STATUS', style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold))),
                    ],
                  ),
                ),

                // Table Rows
                Expanded(
                  child: ListView.separated(
                    itemCount: _taxRates.length,
                    separatorBuilder: (_, _) => Divider(color: AppColors.border, height: 1),
                    itemBuilder: (context, index) {
                      final rate = _taxRates[index];
                      return Padding(
                        padding: const EdgeInsets.symmetric(horizontal: 20, vertical: 14),
                        child: Row(
                          children: [
                            Expanded(
                              flex: 2,
                              child: Row(
                                children: [
                                  Container(
                                    padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
                                    decoration: BoxDecoration(
                                      color: AppColors.primaryGlow,
                                      borderRadius: BorderRadius.circular(4),
                                    ),
                                    child: Text(
                                      rate.stateCode,
                                      style: AppTypography.mono.copyWith(fontWeight: FontWeight.bold, color: AppColors.primaryHover, fontSize: 12),
                                    ),
                                  ),
                                  const SizedBox(width: 8),
                                  Expanded(
                                    child: Text(
                                      rate.stateName,
                                      style: AppTypography.bodySmall.copyWith(fontWeight: FontWeight.w600),
                                      overflow: TextOverflow.ellipsis,
                                    ),
                                  ),
                                ],
                              ),
                            ),
                            Expanded(
                              flex: 2,
                              child: Text(
                                '${(rate.internalIcmsRate * 100).toStringAsFixed(1)}%',
                                style: AppTypography.mono.copyWith(color: AppColors.textPrimary, fontWeight: FontWeight.bold),
                              ),
                            ),
                            Expanded(
                              flex: 2,
                              child: Text(
                                '${(rate.interstateIcmsRate * 100).toStringAsFixed(1)}%',
                                style: AppTypography.mono.copyWith(color: AppColors.textSecondary),
                              ),
                            ),
                            Expanded(
                              flex: 2,
                              child: Text(
                                '${(rate.fcpRate * 100).toStringAsFixed(1)}%',
                                style: AppTypography.mono.copyWith(color: AppColors.textSecondary),
                              ),
                            ),
                            Expanded(
                              flex: 2,
                              child: Text(
                                rate.effectiveYear.toString(),
                                style: AppTypography.mono.copyWith(color: AppColors.textMuted),
                              ),
                            ),
                            Expanded(
                              flex: 1,
                              child: StatusBadge(status: rate.isActive ? 'Active' : 'Inactive'),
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
