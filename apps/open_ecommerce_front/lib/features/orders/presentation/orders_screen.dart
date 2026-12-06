import 'package:open_ecommerce_front/domains/administration/data/services/database_api.dart';
import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import '../../../core/auth/permission_service.dart';
import '../../../core/models/order_model.dart';
import 'package:open_ecommerce_front/domains/ordering/data/ordering_api.dart';
import '../../../core/theme/app_colors.dart';
import '../../../core/theme/app_typography.dart';
import '../../../shared/components/status_badge.dart';

class OrdersScreen extends StatefulWidget {
  final OrderingApi? apiClient;
  final Function(String trackingNumber)? onNavigateToTracking;
  final Function(String invoiceKey)? onNavigateToInvoice;

  const OrdersScreen({
    super.key,
    this.apiClient,
    this.onNavigateToTracking,
    this.onNavigateToInvoice,
  });

  @override
  State<OrdersScreen> createState() => _OrdersScreenState();
}

class _OrdersScreenState extends State<OrdersScreen> {
  late final OrderingApi _apiClient;
  List<OrderModel> _orders = [];
  bool _isLoading = true;
  String _searchQuery = '';
  String _selectedStatusFilter = 'ALL';
  bool _vipOnlyFilter = false;

  final NumberFormat _currencyFormat = NumberFormat.currency(locale: 'pt_BR', symbol: 'R\$');
  final DateFormat _dateFormat = DateFormat('dd/MM/yyyy HH:mm');

  @override
  void initState() {
    super.initState();
    _apiClient = widget.apiClient ?? OrderingApi();
    _loadOrders();
    UserSessionController.instance.addListener(_onUserSessionChanged);
  }

  @override
  void dispose() {
    UserSessionController.instance.removeListener(_onUserSessionChanged);
    super.dispose();
  }

  void _onUserSessionChanged() {
    if (mounted) setState(() {});
  }

  Future<void> _loadOrders() async {
    setState(() => _isLoading = true);
    final orders = await _apiClient.orders.getOrders();
    if (mounted) {
      setState(() {
        _orders = orders;
        _isLoading = false;
      });
    }
  }

  List<OrderModel> get _filteredOrders {
    return _orders.where((order) {
      if (_vipOnlyFilter && !order.isVip) return false;

      if (_selectedStatusFilter != 'ALL') {
        final status = order.status.toUpperCase();
        if (_selectedStatusFilter == 'PENDING' && status != 'PENDING') return false;
        if (_selectedStatusFilter == 'STOCK_RESERVED' && status != 'STOCK_RESERVED') return false;
        if (_selectedStatusFilter == 'DISPATCHED' && status != 'DISPATCHED' && status != 'IN_TRANSIT' && status != 'OUT_FOR_DELIVERY') return false;
        if (_selectedStatusFilter == 'DELIVERED' && status != 'DELIVERED') return false;
        if (_selectedStatusFilter == 'CANCELLED' && status != 'CANCELLED') return false;
      }

      if (_searchQuery.isNotEmpty) {
        final query = _searchQuery.toLowerCase();
        final matchesNumber = order.orderNumber.toLowerCase().contains(query);
        final matchesCustomer = order.customerName.toLowerCase().contains(query);
        final matchesEmail = order.customerEmail.toLowerCase().contains(query);
        final matchesTracking = order.trackingNumber.toLowerCase().contains(query);
        if (!matchesNumber && !matchesCustomer && !matchesEmail && !matchesTracking) return false;
      }

      return true;
    }).toList();
  }

  void _openOrderDetails(OrderModel order) {
    showDialog(
      context: context,
      builder: (context) => _OrderDetailsDialog(
        order: order,
        apiClient: _apiClient,
        onOrderCancelled: () {
          _loadOrders();
          Navigator.of(context).pop();
        },
        onNavigateToTracking: widget.onNavigateToTracking,
        onNavigateToInvoice: widget.onNavigateToInvoice,
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: AppColors.background,
      body: Padding(
        padding: const EdgeInsets.all(24.0),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            // Top Bar: Title & Refresh
            Row(
              children: [
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text(
                        'Orders & Checkout Saga',
                        style: AppTypography.h1.copyWith(color: AppColors.textPrimary),
                      ),
                      const SizedBox(height: 4),
                      Text(
                        'Wolverine Saga Choreography • Stock Reservation • Compensation Ledger',
                        style: AppTypography.bodySmall.copyWith(color: AppColors.textSecondary),
                      ),
                    ],
                  ),
                ),
                IconButton(
                  tooltip: 'Refresh Orders',
                  icon: Icon(Icons.refresh, color: AppColors.textSecondary),
                  onPressed: _loadOrders,
                ),
              ],
            ),
            const SizedBox(height: 20),

            // Filter Bar
            Container(
              padding: const EdgeInsets.all(16),
              decoration: BoxDecoration(
                color: AppColors.surface,
                borderRadius: BorderRadius.circular(12),
                border: Border.all(color: AppColors.border),
              ),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Row(
                    children: [
                      // Search Input
                      Expanded(
                        child: TextField(
                          onChanged: (val) => setState(() => _searchQuery = val),
                          style: AppTypography.bodyMedium.copyWith(color: AppColors.textPrimary),
                          decoration: InputDecoration(
                            hintText: 'Search order #, customer, tracking code...',
                            hintStyle: AppTypography.bodyMedium.copyWith(color: AppColors.textMuted),
                            prefixIcon: Icon(Icons.search, size: 18, color: AppColors.textMuted),
                            filled: true,
                            fillColor: AppColors.surfaceElevated,
                            contentPadding: const EdgeInsets.symmetric(horizontal: 14, vertical: 10),
                            border: OutlineInputBorder(
                              borderRadius: BorderRadius.circular(8),
                              borderSide: BorderSide(color: AppColors.border),
                            ),
                            enabledBorder: OutlineInputBorder(
                              borderRadius: BorderRadius.circular(8),
                              borderSide: BorderSide(color: AppColors.border),
                            ),
                            focusedBorder: OutlineInputBorder(
                              borderRadius: BorderRadius.circular(8),
                              borderSide: const BorderSide(color: AppColors.primary),
                            ),
                          ),
                        ),
                      ),
                      const SizedBox(width: 14),

                      // VIP Filter Toggle
                      FilterChip(
                        selected: _vipOnlyFilter,
                        showCheckmark: false,
                        label: Row(
                          mainAxisSize: MainAxisSize.min,
                          children: [
                            Icon(
                              Icons.star_rounded,
                              size: 16,
                              color: _vipOnlyFilter ? Colors.amber : AppColors.textMuted,
                            ),
                            const SizedBox(width: 6),
                            Text(
                              'VIP (≥ R\$ 10k)',
                              style: AppTypography.caption.copyWith(
                                color: _vipOnlyFilter ? Colors.white : AppColors.textSecondary,
                                fontWeight: FontWeight.w600,
                              ),
                            ),
                          ],
                        ),
                        selectedColor: AppColors.primary,
                        backgroundColor: AppColors.surfaceElevated,
                        side: BorderSide(color: _vipOnlyFilter ? AppColors.primary : AppColors.border),
                        onSelected: (val) => setState(() => _vipOnlyFilter = val),
                      ),
                    ],
                  ),
                  const SizedBox(height: 12),

                  // Status Pills
                  SingleChildScrollView(
                    scrollDirection: Axis.horizontal,
                    child: Row(
                      children: [
                        _buildFilterPill('ALL', 'All Orders (${_orders.length})'),
                        _buildFilterPill('STOCK_RESERVED', 'Stock Reserved'),
                        _buildFilterPill('DISPATCHED', 'Dispatched / In Transit'),
                        _buildFilterPill('DELIVERED', 'Delivered'),
                        _buildFilterPill('PENDING', 'Pending Payment'),
                        _buildFilterPill('CANCELLED', 'Cancelled'),
                      ],
                    ),
                  ),
                ],
              ),
            ),
            const SizedBox(height: 16),

            // Orders Table
            Expanded(
              child: _isLoading
                  ? const Center(child: CircularProgressIndicator())
                  : _filteredOrders.isEmpty
                      ? Center(
                          child: Column(
                            mainAxisSize: MainAxisSize.min,
                            children: [
                              Icon(
                                _orders.isEmpty ? Icons.cloud_queue : Icons.search_off_outlined,
                                size: 48,
                                color: AppColors.textMuted,
                              ),
                              const SizedBox(height: 12),
                              Text(
                                _orders.isEmpty ? 'No Orders in Enterprise Database' : 'No orders matched your filters.',
                                style: AppTypography.h3,
                              ),
                              const SizedBox(height: 6),
                              Text(
                                _orders.isEmpty
                                    ? 'The database is currently empty. Seed realistic enterprise orders to begin.'
                                    : 'Try resetting your filter parameters or search keyword.',
                                style: AppTypography.bodyMedium.copyWith(color: AppColors.textMuted),
                                textAlign: TextAlign.center,
                              ),
                              if (_orders.isEmpty) ...[
                                const SizedBox(height: 16),
                                ElevatedButton.icon(
                                  style: ElevatedButton.styleFrom(
                                    backgroundColor: AppColors.primary,
                                    foregroundColor: Colors.white,
                                    padding: const EdgeInsets.symmetric(horizontal: 18, vertical: 12),
                                    shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(8)),
                                  ),
                                  icon: const Icon(Icons.dataset_linked, size: 18),
                                  label: const Text('Seed Enterprise Data'),
                                  onPressed: () async {
                                    final messenger = ScaffoldMessenger.of(context);
                                    setState(() => _isLoading = true);
                                    final ok = await DatabaseApi(transport: _apiClient.transport).seedEnterpriseData();
                                    await _loadOrders();
                                    if (!mounted) return;
                                    messenger.showSnackBar(
                                      SnackBar(
                                        content: Text(ok ? 'Enterprise data seeded successfully into PostgreSQL!' : 'Failed to seed data.'),
                                        backgroundColor: ok ? AppColors.success : AppColors.error,
                                      ),
                                    );
                                  },
                                ),
                              ],
                            ],
                          ),
                        )
                      : Container(
                          decoration: BoxDecoration(
                            color: AppColors.surface,
                            borderRadius: BorderRadius.circular(12),
                            border: Border.all(color: AppColors.border),
                          ),
                          child: ListView.separated(
                            itemCount: _filteredOrders.length,
                            separatorBuilder: (_, _) => Divider(color: AppColors.border, height: 1),
                            itemBuilder: (context, index) {
                              final order = _filteredOrders[index];
                              return Material(
                                color: Colors.transparent,
                                child: ListTile(
                                contentPadding: const EdgeInsets.symmetric(horizontal: 20, vertical: 8),
                                onTap: () => _openOrderDetails(order),
                                leading: CircleAvatar(
                                  radius: 20,
                                  backgroundColor: order.isVip
                                      ? Colors.amber.withValues(alpha: 0.18)
                                      : AppColors.primary.withValues(alpha: 0.12),
                                  child: Text(
                                    _getInitials(order.customerName),
                                    style: AppTypography.caption.copyWith(
                                      color: order.isVip ? Colors.amber : AppColors.primaryHover,
                                      fontWeight: FontWeight.bold,
                                      fontSize: 12,
                                    ),
                                  ),
                                ),
                                title: Row(
                                  children: [
                                    Text(
                                      order.orderNumber,
                                      style: AppTypography.monoSmall.copyWith(
                                        color: AppColors.primaryHover,
                                        fontWeight: FontWeight.bold,
                                      ),
                                    ),
                                    const SizedBox(width: 12),
                                    Text(
                                      order.customerName,
                                      style: AppTypography.bodyMedium.copyWith(
                                        color: AppColors.textPrimary,
                                        fontWeight: FontWeight.w600,
                                      ),
                                    ),
                                    if (order.isVip) ...[
                                      const SizedBox(width: 8),
                                      Container(
                                        padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 2),
                                        decoration: BoxDecoration(
                                          color: Colors.amber.withValues(alpha: 0.15),
                                          borderRadius: BorderRadius.circular(4),
                                          border: Border.all(color: Colors.amber.withValues(alpha: 0.5)),
                                        ),
                                        child: Row(
                                          mainAxisSize: MainAxisSize.min,
                                          children: [
                                            const Icon(Icons.star, size: 10, color: Colors.amber),
                                            const SizedBox(width: 4),
                                            Text(
                                              'VIP',
                                              style: AppTypography.caption.copyWith(
                                                color: Colors.amber,
                                                fontWeight: FontWeight.bold,
                                                fontSize: 9,
                                              ),
                                            ),
                                          ],
                                        ),
                                      ),
                                    ],
                                    const Spacer(),
                                    Text(
                                      _currencyFormat.format(order.totalAmount),
                                      style: AppTypography.bodyMedium.copyWith(
                                        color: AppColors.textPrimary,
                                        fontWeight: FontWeight.bold,
                                      ),
                                    ),
                                  ],
                                ),
                                subtitle: Padding(
                                  padding: const EdgeInsets.only(top: 6),
                                  child: Row(
                                    children: [
                                      Text(
                                        _dateFormat.format(order.createdAt),
                                        style: AppTypography.caption.copyWith(color: AppColors.textMuted),
                                      ),
                                      const SizedBox(width: 14),
                                      Text(
                                        '${order.items.length} item(s)',
                                        style: AppTypography.caption.copyWith(color: AppColors.textSecondary),
                                      ),
                                      const SizedBox(width: 10),
                                      Container(
                                        padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 2),
                                        decoration: BoxDecoration(
                                          color: AppColors.surfaceElevated,
                                          borderRadius: BorderRadius.circular(4),
                                          border: Border.all(color: AppColors.border),
                                        ),
                                        child: Row(
                                          mainAxisSize: MainAxisSize.min,
                                          children: [
                                            Icon(
                                              order.paymentMethod.toUpperCase() == 'PIX'
                                                  ? Icons.qr_code_2
                                                  : order.paymentMethod.toUpperCase().contains('CARD')
                                                      ? Icons.credit_card
                                                      : Icons.receipt_outlined,
                                              size: 11,
                                              color: order.paymentMethod.toUpperCase() == 'PIX'
                                                  ? AppColors.success
                                                  : AppColors.info,
                                            ),
                                            const SizedBox(width: 4),
                                            Text(
                                              order.paymentMethod.toUpperCase(),
                                              style: AppTypography.caption.copyWith(
                                                fontSize: 9,
                                                fontWeight: FontWeight.w600,
                                                color: AppColors.textPrimary,
                                              ),
                                            ),
                                          ],
                                        ),
                                      ),
                                      const SizedBox(width: 14),
                                      StatusBadge(status: order.status),
                                      const Spacer(),
                                      Icon(Icons.chevron_right, size: 18, color: AppColors.textMuted),
                                    ],
                                  ),
                                ),
                              ),
                            );
                          },
                        ),
                      ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _buildFilterPill(String filterKey, String label) {
    final isSelected = _selectedStatusFilter == filterKey;
    return Padding(
      padding: const EdgeInsets.only(right: 8),
      child: InkWell(
        onTap: () => setState(() => _selectedStatusFilter = filterKey),
        borderRadius: BorderRadius.circular(20),
        child: Container(
          padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
          decoration: BoxDecoration(
            color: isSelected ? AppColors.primary : AppColors.surfaceElevated,
            borderRadius: BorderRadius.circular(20),
            border: Border.all(color: isSelected ? AppColors.primary : AppColors.border),
          ),
          child: Text(
            label,
            style: AppTypography.caption.copyWith(
              color: isSelected ? Colors.white : AppColors.textSecondary,
              fontWeight: isSelected ? FontWeight.w600 : FontWeight.w400,
            ),
          ),
        ),
      ),
    );
  }

  String _getInitials(String name) {
    if (name.isEmpty) return '??';
    final parts = name.trim().split(RegExp(r'\s+'));
    if (parts.length == 1) return parts[0].substring(0, parts[0].length >= 2 ? 2 : 1).toUpperCase();
    return '${parts[0][0]}${parts[parts.length - 1][0]}'.toUpperCase();
  }
}

class _OrderDetailsDialog extends StatefulWidget {
  final OrderModel order;
  final OrderingApi apiClient;
  final VoidCallback onOrderCancelled;
  final Function(String trackingNumber)? onNavigateToTracking;
  final Function(String invoiceKey)? onNavigateToInvoice;

  const _OrderDetailsDialog({
    required this.order,
    required this.apiClient,
    required this.onOrderCancelled,
    this.onNavigateToTracking,
    this.onNavigateToInvoice,
  });

  @override
  State<_OrderDetailsDialog> createState() => _OrderDetailsDialogState();
}

class _OrderDetailsDialogState extends State<_OrderDetailsDialog> {
  bool _isCancelling = false;
  final NumberFormat _currencyFormat = NumberFormat.currency(locale: 'pt_BR', symbol: 'R\$');

  bool get _canCancelOrder {
    final hasPerm = UserSessionController.instance.hasPermission(AppPermission.ordersCancel);
    final isNotFinal = widget.order.status != 'DELIVERED' && widget.order.status != 'CANCELLED';
    return hasPerm && isNotFinal;
  }

  Future<void> _cancelOrder() async {
    setState(() => _isCancelling = true);
    final success = await widget.apiClient.orders.cancelOrder(
      widget.order.id,
      'Cancelled via back-office portal',
      customerId: widget.order.customerId,
    );
    if (mounted) {
      setState(() => _isCancelling = false);
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(success
            ? 'Order cancelled and reserved stock restored.'
            : 'Order was not cancelled.')),
      );
      if (success) widget.onOrderCancelled();
    }
  }

  @override
  Widget build(BuildContext context) {
    final order = widget.order;

    return Dialog(
      backgroundColor: AppColors.surface,
      shape: RoundedRectangleBorder(
        borderRadius: BorderRadius.circular(16),
        side: BorderSide(color: AppColors.border),
      ),
      child: ConstrainedBox(
        constraints: const BoxConstraints(maxWidth: 720, maxHeight: 850),
        child: Padding(
          padding: const EdgeInsets.all(24.0),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              // Header
              Row(
                children: [
                  Container(
                    width: 38,
                    height: 38,
                    decoration: BoxDecoration(
                      color: AppColors.primaryGlow,
                      borderRadius: BorderRadius.circular(10),
                    ),
                    child: const Center(
                      child: Icon(Icons.receipt_long, color: AppColors.primaryHover, size: 20),
                    ),
                  ),
                  const SizedBox(width: 14),
                  Expanded(
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Row(
                          children: [
                            Text(order.orderNumber, style: AppTypography.h3.copyWith(color: AppColors.textPrimary)),
                            const SizedBox(width: 10),
                            StatusBadge(status: order.status),
                          ],
                        ),
                        Text(
                          'Created on ${DateFormat('dd MMMM yyyy, HH:mm').format(order.createdAt)}',
                          style: AppTypography.caption.copyWith(color: AppColors.textMuted),
                        ),
                      ],
                    ),
                  ),
                  IconButton(
                    icon: Icon(Icons.close, color: AppColors.textMuted),
                    onPressed: () => Navigator.of(context).pop(),
                  ),
                ],
              ),
              const SizedBox(height: 20),

              // Wolverine Checkout Saga Visual Step Tracker
              Container(
                padding: const EdgeInsets.all(16),
                decoration: BoxDecoration(
                  color: AppColors.surfaceElevated,
                  borderRadius: BorderRadius.circular(12),
                  border: Border.all(color: AppColors.border),
                ),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Row(
                      children: [
                        const Icon(Icons.hub_outlined, size: 16, color: AppColors.primaryHover),
                        const SizedBox(width: 8),
                        Text(
                          'WOLVERINE CHECKOUT SAGA CHOREOGRAPHY',
                          style: AppTypography.caption.copyWith(
                            color: AppColors.primaryHover,
                            fontWeight: FontWeight.bold,
                            letterSpacing: 1.0,
                          ),
                        ),
                      ],
                    ),
                    const SizedBox(height: 14),
                    _buildSagaTracker(order.sagaStep),
                  ],
                ),
              ),
              const SizedBox(height: 16),

              // Customer & Delivery Address
              Container(
                padding: const EdgeInsets.all(14),
                decoration: BoxDecoration(
                  color: AppColors.surfaceElevated,
                  borderRadius: BorderRadius.circular(10),
                  border: Border.all(color: AppColors.border),
                ),
                child: Row(
                  children: [
                    Expanded(
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          Text('CUSTOMER', style: AppTypography.caption.copyWith(color: AppColors.textMuted, fontSize: 9)),
                          const SizedBox(height: 2),
                          Text(order.customerName, style: AppTypography.bodySmall.copyWith(color: AppColors.textPrimary, fontWeight: FontWeight.bold)),
                          Text(order.customerEmail, style: AppTypography.caption.copyWith(color: AppColors.textSecondary)),
                        ],
                      ),
                    ),
                    Expanded(
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          Text('DESTINATION ADDRESS', style: AppTypography.caption.copyWith(color: AppColors.textMuted, fontSize: 9)),
                          const SizedBox(height: 2),
                          Text(order.shippingAddress, style: AppTypography.bodySmall.copyWith(color: AppColors.textPrimary), maxLines: 2, overflow: TextOverflow.ellipsis),
                        ],
                      ),
                    ),
                  ],
                ),
              ),
              const SizedBox(height: 16),

              // Itemized Table
              Text('ORDER ITEMS (${order.items.length})', style: AppTypography.caption.copyWith(color: AppColors.textMuted, letterSpacing: 1.0)),
              const SizedBox(height: 8),
              Expanded(
                child: Container(
                  decoration: BoxDecoration(
                    color: AppColors.surfaceElevated,
                    borderRadius: BorderRadius.circular(10),
                    border: Border.all(color: AppColors.border),
                  ),
                  child: ListView.separated(
                    itemCount: order.items.length,
                    separatorBuilder: (_, _) => Divider(color: AppColors.border, height: 1),
                    itemBuilder: (context, idx) {
                      final item = order.items[idx];
                      return Padding(
                        padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 10),
                        child: Row(
                          children: [
                            Expanded(
                              flex: 3,
                              child: Column(
                                crossAxisAlignment: CrossAxisAlignment.start,
                                children: [
                                  Text(item.productName, style: AppTypography.bodySmall.copyWith(color: AppColors.textPrimary, fontWeight: FontWeight.w600)),
                                  Text(item.sku, style: AppTypography.monoSmall.copyWith(color: AppColors.textMuted, fontSize: 10)),
                                ],
                              ),
                            ),
                            Text('x${item.quantity}', style: AppTypography.bodySmall.copyWith(color: AppColors.textSecondary)),
                            const SizedBox(width: 24),
                            Text(_currencyFormat.format(item.totalPrice), style: AppTypography.bodySmall.copyWith(color: AppColors.textPrimary, fontWeight: FontWeight.bold)),
                          ],
                        ),
                      );
                    },
                  ),
                ),
              ),
              const SizedBox(height: 16),

              // Total & Actions
              Row(
                children: [
                  Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text('ORDER TOTAL', style: AppTypography.caption.copyWith(color: AppColors.textMuted, fontSize: 10)),
                      Text(_currencyFormat.format(order.totalAmount), style: AppTypography.h2.copyWith(color: AppColors.textPrimary)),
                    ],
                  ),
                  const Spacer(),
                  if (widget.onNavigateToTracking != null)
                    OutlinedButton.icon(
                      icon: const Icon(Icons.local_shipping_outlined, size: 16),
                      label: const Text('Track Fleet'),
                      style: OutlinedButton.styleFrom(
                        foregroundColor: AppColors.primaryHover,
                        side: BorderSide(color: AppColors.border),
                      ),
                      onPressed: () {
                        Navigator.of(context).pop();
                        widget.onNavigateToTracking!(order.trackingNumber);
                      },
                    ),
                  const SizedBox(width: 10),
                  if (_canCancelOrder)
                    ElevatedButton.icon(
                      icon: const Icon(Icons.cancel_outlined, size: 16),
                      label: Text(_isCancelling ? 'Cancelling...' : 'Cancel Order'),
                      style: ElevatedButton.styleFrom(
                        backgroundColor: AppColors.error,
                        foregroundColor: Colors.white,
                      ),
                      onPressed: _isCancelling ? null : _cancelOrder,
                    ),
                ],
              ),
            ],
          ),
        ),
      ),
    );
  }

  Widget _buildSagaTracker(SagaStep currentStep) {
    final steps = [
      {'title': 'Checkout', 'step': SagaStep.cartPlaced},
      {'title': 'Stock Reserved', 'step': SagaStep.stockReserved},
      {'title': 'Payment Settled', 'step': SagaStep.paymentSettled},
      {'title': 'NF-e Key', 'step': SagaStep.fiscalAuthorized},
      {'title': 'Fulfillment', 'step': SagaStep.dispatched},
      {'title': 'Delivered', 'step': SagaStep.delivered},
    ];

    final currentIdx = steps.indexWhere((s) => s['step'] == currentStep);
    final activeIdx = currentIdx >= 0 ? currentIdx : 2;

    return Row(
      children: List.generate(steps.length * 2 - 1, (i) {
        if (i.isOdd) {
          final stepIndex = i ~/ 2;
          final isCompleted = stepIndex < activeIdx;
          return Expanded(
            child: Container(
              height: 2,
              color: isCompleted ? AppColors.success : AppColors.border,
            ),
          );
        }

        final stepIndex = i ~/ 2;
        final isPassed = stepIndex <= activeIdx;
        final isCurrent = stepIndex == activeIdx;
        final label = steps[stepIndex]['title'] as String;

        return Column(
          children: [
            Container(
              width: 22,
              height: 22,
              decoration: BoxDecoration(
                shape: BoxShape.circle,
                color: isPassed ? (isCurrent ? AppColors.primary : AppColors.success) : AppColors.surfaceElevated,
                border: Border.all(
                  color: isPassed ? Colors.transparent : AppColors.border,
                  width: 1.5,
                ),
              ),
              child: Center(
                child: isPassed
                    ? const Icon(Icons.check, size: 12, color: Colors.white)
                    : Text(
                        '${stepIndex + 1}',
                        style: AppTypography.caption.copyWith(color: AppColors.textMuted, fontSize: 9),
                      ),
              ),
            ),
            const SizedBox(height: 4),
            Text(
              label,
              style: AppTypography.caption.copyWith(
                color: isPassed ? AppColors.textPrimary : AppColors.textMuted,
                fontSize: 9,
                fontWeight: isCurrent ? FontWeight.bold : FontWeight.w400,
              ),
            ),
          ],
        );
      }),
    );
  }
}
