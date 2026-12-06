import 'package:open_ecommerce_front/domains/stock/data/stock_api.dart';
import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import '../../../core/auth/permission_service.dart';
import '../../../core/models/finance_model.dart';
import 'package:open_ecommerce_front/domains/finance/data/finance_api.dart';
import '../../../core/theme/app_colors.dart';
import '../../../core/theme/app_typography.dart';
import '../../../shared/components/accessible_tab_strip.dart';
import '../../../shared/components/metric_card.dart';

class FinanceHubScreen extends StatefulWidget {
  final FinanceApi? apiClient;
  final StockApi? stockApi;

  const FinanceHubScreen({super.key, this.apiClient, this.stockApi});

  @override
  State<FinanceHubScreen> createState() => _FinanceHubScreenState();
}

class _FinanceHubScreenState extends State<FinanceHubScreen> with SingleTickerProviderStateMixin {
  late final FinanceApi _apiClient;
  late final StockApi _stockApi = widget.stockApi ?? StockApi(transport: _apiClient.transport);
  late final TabController _tabController;

  List<RestockOrderSummaryModel> _restockOrders = [];
  List<DepartmentBudgetModel> _budgets = [];
  List<VendorInvoiceModel> _vendorInvoices = [];
  CashFlowProjectionModel? _cashFlow;
  List<TaxSettlementGuideModel> _taxGuides = [];
  bool _isLoading = true;

  final NumberFormat _currencyFormat = NumberFormat.currency(locale: 'pt_BR', symbol: 'R\$');
  final DateFormat _dateFormat = DateFormat('dd/MM/yyyy');

  @override
  void initState() {
    super.initState();
    _apiClient = widget.apiClient ?? FinanceApi();
    _tabController = TabController(length: 5, vsync: this);
    _loadFinanceData();
    UserSessionController.instance.addListener(_onUserSessionChanged);
  }

  @override
  void dispose() {
    _tabController.dispose();
    UserSessionController.instance.removeListener(_onUserSessionChanged);
    super.dispose();
  }

  void _onUserSessionChanged() {
    if (mounted) setState(() {});
  }

  Future<void> _loadFinanceData() async {
    setState(() => _isLoading = true);
    final results = await Future.wait([
      _stockApi.restockOrders.getRestockOrders(),
      _apiClient.budgets.getDepartmentBudgets(),
      _apiClient.invoices.getVendorInvoices(),
      _apiClient.treasury.getCashFlowProjections(),
      _apiClient.taxGuides.getTaxSettlementGuides(),
    ]);

    if (mounted) {
      setState(() {
        _restockOrders = results[0] as List<RestockOrderSummaryModel>;
        _budgets = results[1] as List<DepartmentBudgetModel>;
        _vendorInvoices = results[2] as List<VendorInvoiceModel>;
        _cashFlow = results[3] as CashFlowProjectionModel;
        _taxGuides = results[4] as List<TaxSettlementGuideModel>;
        _isLoading = false;
      });
    }
  }

  bool get _canAuthorizeRestock =>
      UserSessionController.instance.hasPermission(AppPermission.financeAuthorizeRestock);

  bool get _canSettleInvoices =>
      UserSessionController.instance.hasPermission(AppPermission.financeSettleInvoice);

  void _showApproveDialog(RestockOrderSummaryModel order) {
    final notesController = TextEditingController();
    showDialog(
      context: context,
      builder: (context) => AlertDialog(
        backgroundColor: AppColors.surface,
        shape: RoundedRectangleBorder(
          borderRadius: BorderRadius.circular(14),
          side: BorderSide(color: AppColors.border),
        ),
        title: Row(
          children: [
            const Icon(Icons.check_circle_outline, color: AppColors.success, size: 22),
            const SizedBox(width: 10),
            Text('Approve Restock Clearance', style: AppTypography.h3.copyWith(color: AppColors.textPrimary)),
          ],
        ),
        content: Column(
          mainAxisSize: MainAxisSize.min,
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text(
              'Commit financial clearance for ${order.orderCode} (${order.supplierName})?',
              style: AppTypography.bodyMedium.copyWith(color: AppColors.textPrimary),
            ),
            const SizedBox(height: 8),
            Text(
              'Estimated Procurement Value: ${_currencyFormat.format(order.totalEstimatedAmount)}',
              style: AppTypography.bodySmall.copyWith(color: AppColors.primaryHover, fontWeight: FontWeight.bold),
            ),
            const SizedBox(height: 16),
            TextField(
              controller: notesController,
              style: AppTypography.bodyMedium.copyWith(color: AppColors.textPrimary),
              decoration: InputDecoration(
                labelText: 'Approval Notes (Optional)',
                labelStyle: AppTypography.bodySmall.copyWith(color: AppColors.textMuted),
                border: OutlineInputBorder(borderRadius: BorderRadius.circular(8)),
              ),
            ),
          ],
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.of(context).pop(),
            child: const Text('Cancel'),
          ),
          ElevatedButton(
            style: ElevatedButton.styleFrom(backgroundColor: AppColors.success, foregroundColor: Colors.white),
            onPressed: () async {
              final messenger = ScaffoldMessenger.of(context);
              Navigator.of(context).pop();
              final user = UserSessionController.instance.currentUser;
              final ok = await _apiClient.authorizations.approveRestockOrder(order.id, user.id, notesController.text);
              if (ok) {
                messenger.showSnackBar(
                  SnackBar(content: Text('Restock order ${order.orderCode} successfully approved!')),
                );
                _loadFinanceData();
              }
            },
            child: const Text('Confirm Approval'),
          ),
        ],
      ),
    );
  }

  void _showDenyDialog(RestockOrderSummaryModel order) {
    final reasonController = TextEditingController();
    showDialog(
      context: context,
      builder: (context) => AlertDialog(
        backgroundColor: AppColors.surface,
        shape: RoundedRectangleBorder(
          borderRadius: BorderRadius.circular(14),
          side: BorderSide(color: AppColors.border),
        ),
        title: Row(
          children: [
            const Icon(Icons.cancel_outlined, color: AppColors.error, size: 22),
            const SizedBox(width: 10),
            Text('Deny Restock Order', style: AppTypography.h3.copyWith(color: AppColors.textPrimary)),
          ],
        ),
        content: Column(
          mainAxisSize: MainAxisSize.min,
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text(
              'Reject financial clearance for ${order.orderCode} (${_currencyFormat.format(order.totalEstimatedAmount)})?',
              style: AppTypography.bodyMedium.copyWith(color: AppColors.textPrimary),
            ),
            const SizedBox(height: 16),
            TextField(
              controller: reasonController,
              style: AppTypography.bodyMedium.copyWith(color: AppColors.textPrimary),
              decoration: InputDecoration(
                labelText: 'Justification Reason (Required)',
                labelStyle: AppTypography.bodySmall.copyWith(color: AppColors.textMuted),
                border: OutlineInputBorder(borderRadius: BorderRadius.circular(8)),
              ),
            ),
          ],
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.of(context).pop(),
            child: const Text('Cancel'),
          ),
          ElevatedButton(
            style: ElevatedButton.styleFrom(backgroundColor: AppColors.error, foregroundColor: Colors.white),
            onPressed: () async {
              if (reasonController.text.trim().isEmpty) return;
              final messenger = ScaffoldMessenger.of(context);
              Navigator.of(context).pop();
              final user = UserSessionController.instance.currentUser;
              final ok = await _apiClient.authorizations.denyRestockOrder(order.id, user.id, reasonController.text);
              if (ok) {
                messenger.showSnackBar(
                  SnackBar(content: Text('Restock order ${order.orderCode} denied and allocation freed.')),
                );
                _loadFinanceData();
              }
            },
            child: const Text('Confirm Rejection'),
          ),
        ],
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final totalAllocated = _budgets.fold<double>(0, (sum, b) => sum + b.allocatedAmount);
    final totalSpent = _budgets.fold<double>(0, (sum, b) => sum + b.spentAmount);
    final totalRemaining = _budgets.fold<double>(0, (sum, b) => sum + b.remainingAmount);

    return Scaffold(
      backgroundColor: AppColors.background,
      body: Padding(
        padding: const EdgeInsets.all(24.0),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            // Header
            Row(
              children: [
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text('Finance & Stock Control', style: AppTypography.h1.copyWith(color: AppColors.textPrimary)),
                      const SizedBox(height: 4),
                      Text(
                        'Procurement Authorizations • Departmental Budgets • Accounts Payable Ledger',
                        style: AppTypography.bodySmall.copyWith(color: AppColors.textSecondary),
                      ),
                    ],
                  ),
                ),
                ElevatedButton.icon(
                  icon: const Icon(Icons.add, size: 16, color: Colors.white),
                  label: const Text('Requisition Restock PO', style: TextStyle(color: Colors.white, fontSize: 12)),
                  style: ElevatedButton.styleFrom(
                    backgroundColor: AppColors.primary,
                    padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 10),
                  ),
                  onPressed: _showCreateRestockRequisitionDialog,
                ),
                const SizedBox(width: 8),
                IconButton(
                  tooltip: 'Refresh Financials',
                  icon: Icon(Icons.refresh, color: AppColors.textSecondary),
                  onPressed: _loadFinanceData,
                ),
              ],
            ),
            const SizedBox(height: 20),

            // Financial Summary Metrics
            Row(
              children: [
                Expanded(
                  child: MetricCard(
                    title: 'TOTAL 2026 BUDGET',
                    value: _currencyFormat.format(totalAllocated),
                    icon: Icons.account_balance_wallet_outlined,
                    trend: 'Allocated Caps',
                    isPositive: true,
                  ),
                ),
                const SizedBox(width: 14),
                Expanded(
                  child: MetricCard(
                    title: 'COMMITTED / SPENT',
                    value: _currencyFormat.format(totalSpent),
                    icon: Icons.pie_chart_outline,
                    trend: '${((totalSpent / (totalAllocated > 0 ? totalAllocated : 1)) * 100).toStringAsFixed(1)}% Used',
                    isPositive: false,
                  ),
                ),
                const SizedBox(width: 14),
                Expanded(
                  child: MetricCard(
                    title: 'REMAINING LIQUIDITY',
                    value: _currencyFormat.format(totalRemaining),
                    icon: Icons.savings_outlined,
                    trend: 'Safe Operating Buffer',
                    isPositive: true,
                  ),
                ),
                const SizedBox(width: 14),
                Expanded(
                  child: MetricCard(
                    title: 'PENDING RESTOCK ORDERS',
                    value: '${_restockOrders.where((r) => r.isPending).length}',
                    icon: Icons.inventory_2_outlined,
                    trend: 'Awaiting Authorization',
                    isPositive: false,
                  ),
                ),
              ],
            ),
            const SizedBox(height: 20),

            // Tab Navigation
            AccessibleTabStrip(
              controller: _tabController,
              tabs: const [
                AccessibleTabItem(icon: Icons.approval, label: 'Restock Procurement Approvals'),
                AccessibleTabItem(icon: Icons.bar_chart, label: 'Departmental Budget Allocation'),
                AccessibleTabItem(icon: Icons.receipt, label: 'Accounts Payable & Vendor Invoices'),
                AccessibleTabItem(icon: Icons.trending_up, label: 'Cash Flow & Treasury Projections'),
                AccessibleTabItem(icon: Icons.account_balance, label: 'Tax Settlements (GNRE/DARF)'),
              ],
            ),
            const SizedBox(height: 16),

            // Tab Content
            Expanded(
              child: _isLoading
                  ? const Center(child: CircularProgressIndicator())
                  : TabBarView(
                      controller: _tabController,
                      children: [
                        _buildRestockApprovalsTab(),
                        _buildBudgetsTab(),
                        _buildVendorInvoicesTab(),
                        _buildCashFlowTab(),
                        _buildTaxSettlementsTab(),
                      ],
                    ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _buildRestockApprovalsTab() {
    return Container(
      decoration: BoxDecoration(
        color: AppColors.surface,
        borderRadius: BorderRadius.circular(12),
        border: Border.all(color: AppColors.border),
      ),
      child: ListView.separated(
        itemCount: _restockOrders.length,
        separatorBuilder: (_, _) => Divider(color: AppColors.border, height: 1),
        itemBuilder: (context, idx) {
          final order = _restockOrders[idx];
          return Material(
            color: Colors.transparent,
            child: ListTile(
              contentPadding: const EdgeInsets.symmetric(horizontal: 20, vertical: 10),
              title: Row(
                children: [
                  Text(
                    order.orderCode,
                    style: AppTypography.monoSmall.copyWith(color: AppColors.primaryHover, fontWeight: FontWeight.bold),
                  ),
                  const SizedBox(width: 12),
                  Text(order.supplierName, style: AppTypography.bodyMedium.copyWith(color: AppColors.textPrimary, fontWeight: FontWeight.w600)),
                  const SizedBox(width: 10),
                  Text(order.supplierCnpj, style: AppTypography.caption.copyWith(color: AppColors.textMuted)),
                  const Spacer(),
                  Text(_currencyFormat.format(order.totalEstimatedAmount), style: AppTypography.bodyMedium.copyWith(color: AppColors.textPrimary, fontWeight: FontWeight.bold)),
                ],
              ),
              subtitle: Padding(
                padding: const EdgeInsets.only(top: 8),
                child: Row(
                  children: [
                    Text('Requested by: ${order.requestedBy}', style: AppTypography.caption.copyWith(color: AppColors.textSecondary)),
                    const SizedBox(width: 14),
                    Text(_dateFormat.format(order.requestedAt), style: AppTypography.caption.copyWith(color: AppColors.textMuted)),
                    const SizedBox(width: 14),
                    _buildRestockStatusBadge(order.status),
                    const Spacer(),
                    if (order.isPending) ...[
                      Tooltip(
                        message: _canAuthorizeRestock ? 'Approve restock clearance' : 'Requires Finance Manager role',
                        child: ElevatedButton.icon(
                          icon: const Icon(Icons.check, size: 14),
                          label: const Text('Approve'),
                          style: ElevatedButton.styleFrom(
                            backgroundColor: AppColors.success,
                            foregroundColor: Colors.white,
                            padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
                          ),
                          onPressed: _canAuthorizeRestock ? () => _showApproveDialog(order) : null,
                        ),
                      ),
                      const SizedBox(width: 8),
                      Tooltip(
                        message: _canAuthorizeRestock ? 'Reject restock request' : 'Requires Finance Manager role',
                        child: OutlinedButton.icon(
                          icon: const Icon(Icons.close, size: 14),
                          label: const Text('Deny'),
                          style: OutlinedButton.styleFrom(
                            foregroundColor: AppColors.error,
                            side: const BorderSide(color: AppColors.error),
                            padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
                          ),
                          onPressed: _canAuthorizeRestock ? () => _showDenyDialog(order) : null,
                        ),
                      ),
                    ],
                  ],
                ),
              ),
            ),
          );
        },
      ),
    );
  }

  Widget _buildBudgetsTab() {
    return Container(
      padding: const EdgeInsets.all(20),
      decoration: BoxDecoration(
        color: AppColors.surface,
        borderRadius: BorderRadius.circular(12),
        border: Border.all(color: AppColors.border),
      ),
      child: ListView.separated(
        itemCount: _budgets.length,
        separatorBuilder: (_, _) => const SizedBox(height: 20),
        itemBuilder: (context, idx) {
          final budget = _budgets[idx];
          final ratio = budget.utilizationRatio.clamp(0.0, 1.0);

          return Container(
            padding: const EdgeInsets.all(16),
            decoration: BoxDecoration(
              color: AppColors.surfaceElevated,
              borderRadius: BorderRadius.circular(10),
              border: Border.all(color: AppColors.border),
            ),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Row(
                  children: [
                    Text(
                      budget.sector,
                      style: AppTypography.bodyMedium.copyWith(color: AppColors.textPrimary, fontWeight: FontWeight.bold),
                    ),
                    const Spacer(),
                    Text(
                      '${_currencyFormat.format(budget.spentAmount + budget.committedAmount)} / ${_currencyFormat.format(budget.allocatedAmount)}',
                      style: AppTypography.monoSmall.copyWith(color: AppColors.textPrimary, fontWeight: FontWeight.w600),
                    ),
                  ],
                ),
                const SizedBox(height: 10),
                ClipRRect(
                  borderRadius: BorderRadius.circular(6),
                  child: LinearProgressIndicator(
                    value: ratio,
                    minHeight: 10,
                    backgroundColor: AppColors.surfaceOverlay,
                    color: ratio > 0.85 ? AppColors.error : (ratio > 0.65 ? AppColors.warning : AppColors.primary),
                  ),
                ),
                const SizedBox(height: 8),
                Row(
                  children: [
                    Text(
                      'Remaining Buffer: ${_currencyFormat.format(budget.remainingAmount)}',
                      style: AppTypography.caption.copyWith(color: AppColors.textMuted),
                    ),
                    const Spacer(),
                    Text(
                      '${(ratio * 100).toStringAsFixed(1)}% Allocated',
                      style: AppTypography.caption.copyWith(color: AppColors.primaryHover, fontWeight: FontWeight.bold),
                    ),
                  ],
                ),
              ],
            ),
          );
        },
      ),
    );
  }

  Widget _buildVendorInvoicesTab() {
    return Container(
      decoration: BoxDecoration(
        color: AppColors.surface,
        borderRadius: BorderRadius.circular(12),
        border: Border.all(color: AppColors.border),
      ),
      child: ListView.separated(
        itemCount: _vendorInvoices.length,
        separatorBuilder: (_, _) => Divider(color: AppColors.border, height: 1),
        itemBuilder: (context, idx) {
          final inv = _vendorInvoices[idx];
          return Material(
            color: Colors.transparent,
            child: ListTile(
              contentPadding: const EdgeInsets.symmetric(horizontal: 20, vertical: 10),
              title: Row(
                children: [
                  Text(
                    inv.invoiceNumber,
                    style: AppTypography.monoSmall.copyWith(color: AppColors.primaryHover, fontWeight: FontWeight.bold),
                  ),
                  const SizedBox(width: 14),
                  Text(inv.supplierName, style: AppTypography.bodyMedium.copyWith(color: AppColors.textPrimary, fontWeight: FontWeight.w600)),
                  const Spacer(),
                  Column(
                    crossAxisAlignment: CrossAxisAlignment.end,
                    children: [
                      Text(_currencyFormat.format(inv.grossAmount), style: AppTypography.bodyMedium.copyWith(color: AppColors.textPrimary, fontWeight: FontWeight.bold)),
                      Text('Tax Withheld: ${_currencyFormat.format(inv.taxWithheld)}', style: AppTypography.caption.copyWith(color: AppColors.textMuted)),
                    ],
                  ),
                ],
              ),
              subtitle: Padding(
                padding: const EdgeInsets.only(top: 8),
                child: Row(
                  children: [
                    Text('Due: ${_dateFormat.format(inv.dueDate)}', style: AppTypography.caption.copyWith(color: AppColors.textSecondary)),
                    const SizedBox(width: 14),
                    _buildPaymentBadge(inv.paymentStatus),
                    const Spacer(),
                    if (!inv.isSettled)
                      Tooltip(
                        message: _canSettleInvoices ? 'Settle vendor invoice' : 'Requires Finance Manager role',
                        child: ElevatedButton(
                          style: ElevatedButton.styleFrom(backgroundColor: AppColors.primary, foregroundColor: Colors.white),
                          onPressed: _canSettleInvoices
                              ? () async {
                                  final messenger = ScaffoldMessenger.of(context);
                                  final ok = await _apiClient.invoices.settleVendorInvoice(inv.id);
                                  messenger.showSnackBar(
                                    SnackBar(content: Text(ok
                                        ? 'Invoice ${inv.invoiceNumber} marked paid in the ledger.'
                                        : 'Invoice ${inv.invoiceNumber} was not paid.')),
                                  );
                                  if (ok) _loadFinanceData();
                                }
                              : null,
                          child: const Text('Settle Payment'),
                        ),
                      ),
                  ],
                ),
              ),
            ),
          );
        },
      ),
    );
  }

  Widget _buildRestockStatusBadge(String status) {
    Color bg;
    Color fg;
    String text = status;

    if (status.toUpperCase().contains('AUTHOR') || status.toUpperCase().contains('APPROV')) {
      bg = AppColors.success.withValues(alpha: 0.15);
      fg = AppColors.success;
      text = 'AUTHORIZED';
    } else if (status.toUpperCase().contains('DENI') || status.toUpperCase().contains('REJECT')) {
      bg = AppColors.error.withValues(alpha: 0.15);
      fg = AppColors.error;
      text = 'DENIED';
    } else {
      bg = AppColors.warning.withValues(alpha: 0.15);
      fg = AppColors.warning;
      text = 'PENDING APPROVAL';
    }

    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
      decoration: BoxDecoration(color: bg, borderRadius: BorderRadius.circular(4)),
      child: Text(text, style: AppTypography.caption.copyWith(color: fg, fontWeight: FontWeight.bold, fontSize: 10)),
    );
  }

  Widget _buildPaymentBadge(String status) {
    final isSettled = status.toUpperCase() == 'SETTLED' || status.toUpperCase() == 'PAID';
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
      decoration: BoxDecoration(
        color: (isSettled ? AppColors.success : AppColors.warning).withValues(alpha: 0.15),
        borderRadius: BorderRadius.circular(4),
      ),
      child: Text(
        isSettled ? 'SETTLED' : 'PENDING PAYMENT',
        style: AppTypography.caption.copyWith(
          color: isSettled ? AppColors.success : AppColors.warning,
          fontWeight: FontWeight.bold,
          fontSize: 10,
        ),
      ),
    );
  }

  Widget _buildCashFlowTab() {
    final cf = _cashFlow;
    if (cf == null) return const Center(child: CircularProgressIndicator());

    return SingleChildScrollView(
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            children: [
              Expanded(
                child: MetricCard(
                  title: 'PROJECTED 30D INFLOWS',
                  value: _currencyFormat.format(cf.projected30DayInflow),
                  icon: Icons.trending_up,
                  trend: 'Remaining departmental budget',
                  isPositive: true,
                ),
              ),
              const SizedBox(width: 14),
              Expanded(
                child: MetricCard(
                  title: 'PROJECTED 30D OUTFLOWS',
                  value: _currencyFormat.format(cf.projected30DayOutflow),
                  icon: Icons.trending_down,
                  trend: 'Vendor invoices due in 30 days',
                  isPositive: false,
                ),
              ),
              const SizedBox(width: 14),
              Expanded(
                child: MetricCard(
                  title: 'NET 30D CASH RUNWAY',
                  value: '${cf.cashRunwayDays} Days',
                  icon: Icons.speed,
                  trend: 'Liquidity Ratio: ${cf.liquidityRatio.toStringAsFixed(2)}x',
                  isPositive: true,
                ),
              ),
              const SizedBox(width: 14),
              Expanded(
                child: MetricCard(
                  title: 'NET CASH FLOW',
                  value: _currencyFormat.format(cf.netCashFlow),
                  icon: Icons.savings,
                  trend: '+R\$ 626.6k Operating Surplus',
                  isPositive: true,
                ),
              ),
            ],
          ),
          const SizedBox(height: 20),

          // Cash Flow Ratio & Inflow vs Outflow Meter
          _buildCashFlowRatioMeter(cf),

          // Daily Projections Table
          Container(
            decoration: BoxDecoration(
              color: AppColors.surface,
              borderRadius: BorderRadius.circular(12),
              border: Border.all(color: AppColors.border),
            ),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Padding(
                  padding: const EdgeInsets.all(16.0),
                  child: Row(
                    mainAxisAlignment: MainAxisAlignment.spaceBetween,
                    children: [
                      Text('14-Day Chronological Liquidity Schedule', style: AppTypography.h3.copyWith(color: AppColors.textPrimary)),
                      Text('Source: Wolverine Outbox + Bank Clearing API', style: AppTypography.caption),
                    ],
                  ),
                ),
                Divider(color: AppColors.border, height: 1),
                ListView.separated(
                  shrinkWrap: true,
                  physics: const NeverScrollableScrollPhysics(),
                  itemCount: cf.dailyEntries.length,
                  separatorBuilder: (_, _) => Divider(color: AppColors.border, height: 1),
                  itemBuilder: (context, index) {
                    final item = cf.dailyEntries[index];
                    return Padding(
                      padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 12),
                      child: Row(
                        children: [
                          Expanded(
                            flex: 2,
                            child: Column(
                              crossAxisAlignment: CrossAxisAlignment.start,
                              children: [
                                Text(item.date, style: AppTypography.monoSmall.copyWith(fontWeight: FontWeight.bold)),
                                Text('Balance: ${_currencyFormat.format(item.cumulativeBalance)}', style: AppTypography.caption),
                              ],
                            ),
                          ),
                          Expanded(
                            flex: 3,
                            child: Column(
                              crossAxisAlignment: CrossAxisAlignment.start,
                              children: [
                                Text('+${_currencyFormat.format(item.inflowAmount)}', style: AppTypography.bodySmall.copyWith(color: AppColors.success, fontWeight: FontWeight.bold)),
                                Text(item.inflowDescription, style: AppTypography.caption, overflow: TextOverflow.ellipsis),
                              ],
                            ),
                          ),
                          Expanded(
                            flex: 3,
                            child: Column(
                              crossAxisAlignment: CrossAxisAlignment.start,
                              children: [
                                Text('-${_currencyFormat.format(item.outflowAmount)}', style: AppTypography.bodySmall.copyWith(color: AppColors.error, fontWeight: FontWeight.bold)),
                                Text(item.outflowDescription, style: AppTypography.caption, overflow: TextOverflow.ellipsis),
                              ],
                            ),
                          ),
                          Expanded(
                            flex: 2,
                            child: Column(
                              crossAxisAlignment: CrossAxisAlignment.end,
                              children: [
                                Text(
                                  item.netDay >= 0 ? '+${_currencyFormat.format(item.netDay)}' : _currencyFormat.format(item.netDay),
                                  style: AppTypography.monoSmall.copyWith(
                                    color: item.netDay >= 0 ? AppColors.success : AppColors.error,
                                    fontWeight: FontWeight.bold,
                                  ),
                                ),
                                Text('Net Day', style: AppTypography.caption),
                              ],
                            ),
                          ),
                        ],
                      ),
                    );
                  },
                ),
              ],
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildTaxSettlementsTab() {
    final canSettleTaxes = UserSessionController.instance.hasAnyPermission([
      AppPermission.financeSettleTaxes,
      AppPermission.financeSettleInvoice,
    ]);

    return Container(
      decoration: BoxDecoration(
        color: AppColors.surface,
        borderRadius: BorderRadius.circular(12),
        border: Border.all(color: AppColors.border),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Padding(
            padding: const EdgeInsets.all(16.0),
            child: Row(
              mainAxisAlignment: MainAxisAlignment.spaceBetween,
              children: [
                Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text('Brazilian Fiscal Tax Guides (GNRE / DARF)', style: AppTypography.h3.copyWith(color: AppColors.textPrimary)),
                    Text('Guides stored in the finance ledger. Nothing is sent to SEFAZ.', style: AppTypography.caption),
                    TextButton(
                      onPressed: () async {
                        final amount = TextEditingController();
                        final description = TextEditingController(text: 'GNRE DIFAL');
                        final saved = await showDialog<bool>(
                          context: context,
                          builder: (ctx) => AlertDialog(
                            title: const Text('Record tax guide'),
                            content: Column(
                              mainAxisSize: MainAxisSize.min,
                              children: [
                                TextField(controller: description, decoration: const InputDecoration(labelText: 'Description')),
                                TextField(controller: amount, decoration: const InputDecoration(labelText: 'Amount'), keyboardType: TextInputType.number),
                              ],
                            ),
                            actions: [
                              TextButton(onPressed: () => Navigator.pop(ctx, false), child: const Text('Cancel')),
                              TextButton(onPressed: () => Navigator.pop(ctx, true), child: const Text('Save')),
                            ],
                          ),
                        );
                        if (saved != true) return;
                        final parsed = double.tryParse(amount.text.replaceAll(',', '.')) ?? 0;
                        final ok = await _apiClient.taxGuides.openTaxGuide(taxType: 'GNRE_DIFAL', description: description.text, amount: parsed);
                        amount.dispose();
                        description.dispose();
                        if (!mounted) return;
                        if (ok) await _loadFinanceData();
                      },
                      child: const Text('Record guide'),
                    ),
                  ],
                ),
                Container(
                  padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 6),
                  decoration: BoxDecoration(color: AppColors.surfaceElevated, borderRadius: BorderRadius.circular(6)),
                  child: Text('${_taxGuides.where((g) => !g.isPaid).length} open guides', style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold)),
                ),
              ],
            ),
          ),
          Divider(color: AppColors.border, height: 1),
          Expanded(
            child: ListView.separated(
              itemCount: _taxGuides.length,
              separatorBuilder: (_, _) => Divider(color: AppColors.border, height: 1),
              itemBuilder: (context, index) {
                final guide = _taxGuides[index];
                return Padding(
                  padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 12),
                  child: Row(
                    children: [
                      Container(
                        padding: const EdgeInsets.all(8),
                        decoration: BoxDecoration(
                          color: guide.isPaid ? AppColors.successBg : AppColors.warningBg,
                          borderRadius: BorderRadius.circular(8),
                        ),
                        child: Icon(
                          guide.isPaid ? Icons.check_circle_outline : Icons.receipt_long,
                          color: guide.isPaid ? AppColors.success : AppColors.warning,
                          size: 20,
                        ),
                      ),
                      const SizedBox(width: 14),
                      Expanded(
                        flex: 3,
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            Text(guide.guideCode, style: AppTypography.monoSmall.copyWith(fontWeight: FontWeight.bold, color: AppColors.textPrimary)),
                            Text(guide.description, style: AppTypography.bodySmall),
                            Text('Due: ${guide.dueDate} • Competence: ${guide.competenceMonth}', style: AppTypography.caption),
                          ],
                        ),
                      ),
                      Expanded(
                        flex: 2,
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            Text(_currencyFormat.format(guide.amount), style: AppTypography.h3.copyWith(fontSize: 14, color: AppColors.textPrimary)),
                            Text('Barcode: ${guide.barcode.substring(0, 15)}...', style: AppTypography.caption),
                          ],
                        ),
                      ),
                      _buildPaymentBadge(guide.status),
                      const SizedBox(width: 14),
                      ElevatedButton(
                        style: ElevatedButton.styleFrom(
                          backgroundColor: (!guide.isPaid && canSettleTaxes) ? AppColors.primary : AppColors.textDisabled,
                          padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 8),
                        ),
                        onPressed: (!guide.isPaid && canSettleTaxes)
                            ? () async {
                                final messenger = ScaffoldMessenger.of(context);
                                final ok = await _apiClient.taxGuides.settleTaxGuide(guide.id);
                                if (ok && mounted) {
                                  messenger.showSnackBar(
                                    SnackBar(content: Text(ok ? 'Guide ${guide.guideCode} marked paid in the finance ledger.' : 'The finance ledger did not settle ${guide.guideCode}.')),
                                  );
                                  _loadFinanceData();
                                }
                              }
                            : null,
                        child: Text(guide.isPaid ? 'Settled' : 'Liquidar Guia', style: const TextStyle(color: Colors.white, fontSize: 11)),
                      ),
                    ],
                  ),
                );
              },
            ),
          ),
        ],
      ),
    );
  }

  void _showCreateRestockRequisitionDialog() {
    final supplierController = TextEditingController(text: 'NVIDIA Brasil Distribuição Ltda');
    final cnpjController = TextEditingController(text: '04.821.901/0001-44');
    final amountController = TextEditingController(text: '95000.00');
    final itemsController = TextEditingController(text: '15');
    final justController = TextEditingController(text: 'Enterprise AI accelerator restock for Q4 demand');
    final stateController = TextEditingController(text: 'SP');
    final zipController = TextEditingController(text: '01310-100');
    final neighbourhoodController = TextEditingController(text: 'Bela Vista');
    final streetController = TextEditingController(text: 'Av. Paulista, 1578');

    showDialog(
      context: context,
      builder: (ctx) => AlertDialog(
        backgroundColor: AppColors.surface,
        title: Row(
          children: [
            const Icon(Icons.inventory, color: AppColors.primary),
            const SizedBox(width: 10),
            Text('Requisition Restock Order', style: AppTypography.h2),
          ],
        ),
        content: SingleChildScrollView(
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              TextField(
                controller: supplierController,
                decoration: const InputDecoration(labelText: 'Supplier Name'),
              ),
              const SizedBox(height: 10),
              TextField(
                controller: cnpjController,
                decoration: const InputDecoration(labelText: 'Supplier CNPJ'),
              ),
              const SizedBox(height: 10),
              TextField(
                controller: amountController,
                keyboardType: TextInputType.number,
                decoration: const InputDecoration(labelText: 'Estimated Amount (R\$)'),
              ),
              const SizedBox(height: 10),
              TextField(
                controller: itemsController,
                keyboardType: TextInputType.number,
                decoration: const InputDecoration(labelText: 'Quantity of the first catalog product'),
              ),
              const SizedBox(height: 10),
              TextField(
                controller: streetController,
                decoration: const InputDecoration(labelText: 'Supplier street'),
              ),
              const SizedBox(height: 10),
              TextField(
                controller: neighbourhoodController,
                decoration: const InputDecoration(labelText: 'Neighbourhood'),
              ),
              const SizedBox(height: 10),
              Row(
                children: [
                  Expanded(
                    child: TextField(
                      controller: stateController,
                      decoration: const InputDecoration(labelText: 'State'),
                    ),
                  ),
                  const SizedBox(width: 10),
                  Expanded(
                    child: TextField(
                      controller: zipController,
                      decoration: const InputDecoration(labelText: 'CEP'),
                    ),
                  ),
                ],
              ),
              const SizedBox(height: 10),
              TextField(
                controller: justController,
                decoration: const InputDecoration(labelText: 'Procurement Justification'),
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
              final amt = double.tryParse(amountController.text) ?? 0;
              final items = int.tryParse(itemsController.text) ?? 0;
              final supplierName = supplierController.text;
              final supplierCnpj = cnpjController.text;
              final justification = justController.text;
              final state = stateController.text;
              final zipCode = zipController.text;
              final neighbourhood = neighbourhoodController.text;
              final street = streetController.text;
              final messenger = ScaffoldMessenger.of(context);
              Navigator.pop(ctx);
              final result = await _stockApi.restockOrders.createRestockOrderRequisition(
                supplierName: supplierName,
                supplierCnpj: supplierCnpj,
                estimatedAmount: amt,
                justification: justification,
                totalItems: items,
                state: state,
                zipCode: zipCode,
                neighbourhood: neighbourhood,
                street: street,
              );
              final saved = result != null && result['id'] != null;
              final code = result?['orderCode']?.toString() ?? '';
              final product = result?['productName']?.toString() ?? '';
              final message = saved
                  ? 'Restock $code saved for $product. It stays pending finance approval.'
                  : (result?['message']?.toString() ?? 'Restock requisition was not saved.');
              messenger.showSnackBar(SnackBar(content: Text(message)));
              if (saved) _loadFinanceData();
            },
            child: const Text('Submit Requisition', style: TextStyle(color: Colors.white)),
          ),
        ],
      ),
    );
  }

  Widget _buildCashFlowRatioMeter(CashFlowProjectionModel cf) {
    final totalFlow = cf.projected30DayInflow + cf.projected30DayOutflow;
    final inflowPct = totalFlow > 0 ? (cf.projected30DayInflow / totalFlow) : 0.5;
    final outflowPct = totalFlow > 0 ? (cf.projected30DayOutflow / totalFlow) : 0.5;

    return Container(
      padding: const EdgeInsets.all(20),
      margin: const EdgeInsets.only(bottom: 20),
      decoration: BoxDecoration(
        color: AppColors.surface,
        borderRadius: BorderRadius.circular(12),
        border: Border.all(color: AppColors.border),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            mainAxisAlignment: MainAxisAlignment.spaceBetween,
            children: [
              Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text('30-Day Cash Flow Ratio & Operating Health Meter', style: AppTypography.h3),
                  const SizedBox(height: 2),
                  Text('Inflow liquidity coverage vs committed procurement & overhead obligations', style: AppTypography.caption.copyWith(color: AppColors.textMuted)),
                ],
              ),
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
                decoration: BoxDecoration(
                  color: AppColors.success.withValues(alpha: 0.15),
                  borderRadius: BorderRadius.circular(6),
                  border: Border.all(color: AppColors.success.withValues(alpha: 0.3)),
                ),
                child: Row(
                  mainAxisSize: MainAxisSize.min,
                  children: [
                    const Icon(Icons.shield_outlined, size: 14, color: AppColors.success),
                    const SizedBox(width: 6),
                    Text(
                      'HEALTHY LIQUIDITY BUFFER',
                      style: AppTypography.caption.copyWith(color: AppColors.success, fontWeight: FontWeight.bold, fontSize: 10),
                    ),
                  ],
                ),
              ),
            ],
          ),
          const SizedBox(height: 16),
          ClipRRect(
            borderRadius: BorderRadius.circular(8),
            child: SizedBox(
              height: 22,
              child: Row(
                children: [
                  Expanded(
                    flex: (inflowPct * 1000).toInt(),
                    child: Container(
                      color: AppColors.success,
                      child: Center(
                        child: Text(
                          'Inflows: ${(inflowPct * 100).toStringAsFixed(1)}%',
                          style: AppTypography.caption.copyWith(color: Colors.white, fontWeight: FontWeight.bold, fontSize: 10),
                        ),
                      ),
                    ),
                  ),
                  const SizedBox(width: 2),
                  Expanded(
                    flex: (outflowPct * 1000).toInt(),
                    child: Container(
                      color: AppColors.error,
                      child: Center(
                        child: Text(
                          'Outflows: ${(outflowPct * 100).toStringAsFixed(1)}%',
                          style: AppTypography.caption.copyWith(color: Colors.white, fontWeight: FontWeight.bold, fontSize: 10),
                        ),
                      ),
                    ),
                  ),
                ],
              ),
            ),
          ),
          const SizedBox(height: 12),
          Row(
            mainAxisAlignment: MainAxisAlignment.spaceBetween,
            children: [
              Row(
                children: [
                  Container(width: 10, height: 10, decoration: const BoxDecoration(color: AppColors.success, shape: BoxShape.circle)),
                  const SizedBox(width: 6),
                  Text('Receivables & Sales Inflows: ${_currencyFormat.format(cf.projected30DayInflow)}', style: AppTypography.caption.copyWith(color: AppColors.textSecondary, fontWeight: FontWeight.w600)),
                ],
              ),
              Row(
                children: [
                  Container(width: 10, height: 10, decoration: const BoxDecoration(color: AppColors.error, shape: BoxShape.circle)),
                  const SizedBox(width: 6),
                  Text('Obligations & Payroll Outflows: ${_currencyFormat.format(cf.projected30DayOutflow)}', style: AppTypography.caption.copyWith(color: AppColors.textSecondary, fontWeight: FontWeight.w600)),
                ],
              ),
            ],
          ),
        ],
      ),
    );
  }
}
