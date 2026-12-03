import '../../../core/auth/permission_service.dart';
import 'package:flutter/material.dart';
import '../../../core/models/saas_models.dart';
import '../../../core/models/stock_model.dart';
import 'package:open_ecommerce_front/domains/storefront/data/storefront_api.dart';
import 'package:open_ecommerce_front/domains/administration/application/tenant_controller.dart';
import '../../../core/theme/app_colors.dart';
import '../../../core/theme/app_typography.dart';

class StorefrontScreen extends StatefulWidget {
  final ValueChanged<String>? onTrackShipment;

  const StorefrontScreen({super.key, this.onTrackShipment});

  @override
  State<StorefrontScreen> createState() => _StorefrontScreenState();
}

class _StorefrontScreenState extends State<StorefrontScreen> {
  final StorefrontApi _api = StorefrontApi();
  List<StockProductModel> _products = [];
  final Map<String, int> _cart = {}; // productId -> quantity
  List<CarrierRateQuoteModel> _shippingQuotes = [];
  CarrierRateQuoteModel? _selectedQuote;
  bool _isLoading = true;
  String _cep = '01310-200';
  String _selectedPaymentMethod = 'PIX';

  @override
  void initState() {
    super.initState();
    _loadStorefrontData();
    TenantController.instance.addListener(_onTenantChanged);
  }

  @override
  void dispose() {
    TenantController.instance.removeListener(_onTenantChanged);
    super.dispose();
  }

  void _onTenantChanged() {
    if (mounted) _loadStorefrontData();
  }

  Future<void> _loadStorefrontData() async {
    setState(() => _isLoading = true);
    final summary = await _api.catalog.getStorefrontCatalog();
    if (mounted) {
      final list = summary?.products ?? [];
      setState(() {
        _products = list;
        _isLoading = false;
      });
      _calculateShipping();
    }
  }

  Future<void> _calculateShipping() async {
    final quotes = await _api.quotes.calculateShippingQuotes(_cep, 'SP', 2.0, 1500.0);
    if (mounted) {
      setState(() {
        _shippingQuotes = quotes;
        _selectedQuote = quotes.isEmpty
            ? null
            : quotes.firstWhere((q) => q.isRecommended, orElse: () => quotes.first);
      });
    }
  }

  void _addToCart(StockProductModel product) {
    setState(() {
      _cart[product.id] = (_cart[product.id] ?? 0) + 1;
    });
    ScaffoldMessenger.of(context).showSnackBar(
      SnackBar(
        content: Text('${product.name} added to cart!'),
        duration: const Duration(seconds: 1),
      ),
    );
  }

  double get _cartSubtotal {
    double total = 0.0;
    for (final entry in _cart.entries) {
      final p = _products.firstWhere((item) => item.id == entry.key, orElse: () => _products.first);
      total += p.price * entry.value;
    }
    return total;
  }

  int get _cartTotalItems => _cart.values.fold(0, (sum, count) => sum + count);

  String _formatBrl(double val) {
    return 'R\$ ${val.toStringAsFixed(2).replaceAll('.', ',')}';
  }

  void _openCheckoutSheet() {
    if (_cart.isEmpty) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('Your shopping cart is empty!')),
      );
      return;
    }

    final nameCtrl = TextEditingController(text: 'Mariana Costa');
    final emailCtrl = TextEditingController(text: UserSessionController.instance.currentUser.email);
    final cpfCtrl = TextEditingController(text: '123.456.789-00');
    final streetCtrl = TextEditingController(text: 'Av. Paulista, 1578');
    final neighbourhoodCtrl = TextEditingController(text: 'Bela Vista');
    final cityCtrl = TextEditingController(text: 'São Paulo');
    final stateCtrl = TextEditingController(text: 'SP');
    final cepCtrl = TextEditingController(text: _cep);

    showModalBottomSheet(
      context: context,
      isScrollControlled: true,
      backgroundColor: AppColors.surface,
      shape: const RoundedRectangleBorder(borderRadius: BorderRadius.vertical(top: Radius.circular(20))),
      builder: (ctx) {
        return StatefulBuilder(
          builder: (ctx, setSheetState) {
            final shippingCost = _selectedQuote?.shippingPriceBrl ?? 0.0;
            final grandTotal = _cartSubtotal + shippingCost;

            return Padding(
              padding: EdgeInsets.only(
                bottom: MediaQuery.of(ctx).viewInsets.bottom,
                left: 24,
                right: 24,
                top: 24,
              ),
              child: SingleChildScrollView(
                child: Column(
                  mainAxisSize: MainAxisSize.min,
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Row(
                      mainAxisAlignment: MainAxisAlignment.spaceBetween,
                      children: [
                        Text('Instant Checkout', style: AppTypography.h2),
                        IconButton(
                          icon: const Icon(Icons.close),
                          onPressed: () => Navigator.pop(ctx),
                        ),
                      ],
                    ),
                    const SizedBox(height: 14),
                    Text('Customer & Delivery Address', style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold)),
                    const SizedBox(height: 8),
                    TextField(
                      controller: nameCtrl,
                      decoration: const InputDecoration(labelText: 'Full Name', prefixIcon: Icon(Icons.person, size: 18)),
                    ),
                    const SizedBox(height: 10),
                    TextField(
                      controller: cpfCtrl,
                      decoration: const InputDecoration(labelText: 'CPF', prefixIcon: Icon(Icons.badge, size: 18)),
                    ),
                    const SizedBox(height: 10),
                    TextField(
                      controller: streetCtrl,
                      decoration: const InputDecoration(labelText: 'Street', prefixIcon: Icon(Icons.home, size: 18)),
                    ),
                    const SizedBox(height: 10),
                    Row(
                      children: [
                        Expanded(
                          child: TextField(
                            controller: neighbourhoodCtrl,
                            decoration: const InputDecoration(labelText: 'Neighbourhood'),
                          ),
                        ),
                        const SizedBox(width: 10),
                        Expanded(
                          child: TextField(
                            controller: cityCtrl,
                            decoration: const InputDecoration(labelText: 'City'),
                          ),
                        ),
                        const SizedBox(width: 10),
                        SizedBox(
                          width: 80,
                          child: TextField(
                            controller: stateCtrl,
                            decoration: const InputDecoration(labelText: 'State'),
                          ),
                        ),
                      ],
                    ),
                    const SizedBox(height: 10),
                    Row(
                      children: [
                        Expanded(
                          flex: 3,
                          child: TextField(
                            controller: emailCtrl,
                            readOnly: true,
                            decoration: const InputDecoration(labelText: 'Email', prefixIcon: Icon(Icons.email, size: 18)),
                          ),
                        ),
                        const SizedBox(width: 10),
                        Expanded(
                          flex: 2,
                          child: TextField(
                            controller: cepCtrl,
                            decoration: const InputDecoration(labelText: 'CEP', prefixIcon: Icon(Icons.local_shipping, size: 18)),
                            onChanged: (val) {
                              _cep = val;
                              _calculateShipping().then((_) => setSheetState(() {}));
                            },
                          ),
                        ),
                      ],
                    ),
                    const SizedBox(height: 16),
                    Text('Select Logistics Carrier & Delivery Speed', style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold)),
                    const SizedBox(height: 8),
                    Column(
                      children: _shippingQuotes.map((q) {
                        final isSel = _selectedQuote?.carrierKey == q.carrierKey;
                        return InkWell(
                          onTap: () => setSheetState(() => _selectedQuote = q),
                          borderRadius: BorderRadius.circular(8),
                          child: Container(
                            margin: const EdgeInsets.only(bottom: 8),
                            padding: const EdgeInsets.all(12),
                            decoration: BoxDecoration(
                              color: isSel ? AppColors.primary.withValues(alpha: 0.1) : AppColors.surfaceOverlay,
                              borderRadius: BorderRadius.circular(8),
                              border: Border.all(
                                color: isSel ? AppColors.primary : AppColors.border,
                                width: isSel ? 2 : 1,
                              ),
                            ),
                            child: Row(
                              mainAxisAlignment: MainAxisAlignment.spaceBetween,
                              children: [
                                Row(
                                  children: [
                                    Icon(
                                      Icons.local_shipping,
                                      size: 18,
                                      color: isSel ? AppColors.primary : AppColors.textMuted,
                                    ),
                                    const SizedBox(width: 10),
                                    Column(
                                      crossAxisAlignment: CrossAxisAlignment.start,
                                      children: [
                                        Row(
                                          children: [
                                            Text(q.carrierName, style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 13)),
                                            if (q.isRecommended) ...[
                                              const SizedBox(width: 6),
                                              Container(
                                                padding: const EdgeInsets.symmetric(horizontal: 5, vertical: 1),
                                                decoration: BoxDecoration(
                                                  color: AppColors.success.withValues(alpha: 0.2),
                                                  borderRadius: BorderRadius.circular(4),
                                                ),
                                                child: const Text('RECOMMENDED', style: TextStyle(fontSize: 9, color: AppColors.success, fontWeight: FontWeight.bold)),
                                              ),
                                            ],
                                          ],
                                        ),
                                        Text('Estimated: ${q.estimatedDeliveryDate} (${q.estimatedDeliveryDays} day)', style: AppTypography.caption.copyWith(fontSize: 11, color: AppColors.textMuted)),
                                      ],
                                    ),
                                  ],
                                ),
                                Text(_formatBrl(q.shippingPriceBrl), style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 14)),
                              ],
                            ),
                          ),
                        );
                      }).toList(),
                    ),
                    const SizedBox(height: 14),
                    Text('Payment Method', style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold)),
                    const SizedBox(height: 8),
                    Row(
                      children: [
                        _buildPaymentChip('PIX', Icons.qr_code, setSheetState),
                        const SizedBox(width: 8),
                        _buildPaymentChip('CREDIT_CARD', Icons.credit_card, setSheetState),
                        const SizedBox(width: 8),
                        _buildPaymentChip('BOLETO', Icons.receipt, setSheetState),
                      ],
                    ),
                    const SizedBox(height: 20),
                    const Divider(),
                    const SizedBox(height: 10),
                    Row(
                      mainAxisAlignment: MainAxisAlignment.spaceBetween,
                      children: [
                        const Text('Items Subtotal:'),
                        Text(_formatBrl(_cartSubtotal)),
                      ],
                    ),
                    const SizedBox(height: 4),
                    Row(
                      mainAxisAlignment: MainAxisAlignment.spaceBetween,
                      children: [
                        Text('Shipping (${_selectedQuote?.carrierName ?? "Freight"}):'),
                        Text(_formatBrl(shippingCost)),
                      ],
                    ),
                    const SizedBox(height: 6),
                    Row(
                      mainAxisAlignment: MainAxisAlignment.spaceBetween,
                      children: [
                        Text('Grand Total:', style: AppTypography.h3),
                        Text(_formatBrl(grandTotal), style: AppTypography.h2.copyWith(color: AppColors.primary, fontSize: 22)),
                      ],
                    ),
                    const SizedBox(height: 20),
                    SizedBox(
                      width: double.infinity,
                      child: ElevatedButton(
                        style: ElevatedButton.styleFrom(
                          backgroundColor: AppColors.success,
                          foregroundColor: Colors.white,
                          padding: const EdgeInsets.symmetric(vertical: 14),
                        ),
                        onPressed: () async {
                          final name = nameCtrl.text.trim();
                          final email = emailCtrl.text.trim();
                          final cpf = cpfCtrl.text.trim();
                          final street = streetCtrl.text.trim();
                          final neighbourhood = neighbourhoodCtrl.text.trim();
                          final city = cityCtrl.text.trim();
                          final state = stateCtrl.text.trim();
                          final cep = cepCtrl.text.trim();
                          Navigator.pop(ctx);
                          await _executeCheckout(
                            name: name,
                            email: email,
                            cpf: cpf,
                            street: street,
                            neighbourhood: neighbourhood,
                            city: city,
                            state: state,
                            cep: cep,
                          );
                        },
                        child: Text('Confirm Order & Pay ${_formatBrl(grandTotal)}'),
                      ),
                    ),
                    const SizedBox(height: 24),
                  ],
                ),
              ),
            );
          },
        );
      },
    );
  }

  Widget _buildPaymentChip(String method, IconData icon, StateSetter setSheetState) {
    final isSel = _selectedPaymentMethod == method;
    return ChoiceChip(
      avatar: Icon(icon, size: 16, color: isSel ? AppColors.primary : AppColors.textMuted),
      label: Text(method),
      selected: isSel,
      onSelected: (_) => setSheetState(() => _selectedPaymentMethod = method),
      selectedColor: AppColors.primary.withValues(alpha: 0.15),
    );
  }

  Future<void> _executeCheckout({
    required String name,
    required String email,
    required String cpf,
    required String street,
    required String neighbourhood,
    required String city,
    required String state,
    required String cep,
  }) async {
    final itemsList = <Map<String, dynamic>>[];
    for (final entry in _cart.entries) {
      final p = _products.firstWhere((prod) => prod.id == entry.key);
      itemsList.add({
        'productId': p.id,
        'productName': p.name,
        'sku': p.sku ?? 'SKU-001',
        'unitPriceBrl': p.price,
        'quantity': entry.value,
      });
    }

    final payload = {
      'customerName': name,
      'customerEmail': email,
      'customerCpf': cpf,
      'street': street,
      'neighborhood': neighbourhood,
      'city': city,
      'state': state,
      'cep': cep,
      'carrierKey': _selectedQuote?.carrierKey ?? 'loggi',
      'shippingCostBrl': _selectedQuote?.shippingPriceBrl ?? 28.50,
      'paymentMethod': _selectedPaymentMethod,
      'items': itemsList,
    };

    final res = await _api.checkout.storefrontCheckout(payload);
    if (res != null && mounted) {
      setState(() => _cart.clear());
      _showSuccessDialog(res);
    } else if (mounted) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('Checkout did not persist the order. Check stock and the address.')),
      );
    }
  }

  void _showSuccessDialog(StorefrontCheckoutResponseModel res) {
    showDialog(
      context: context,
      barrierDismissible: false,
      builder: (ctx) => AlertDialog(
        backgroundColor: AppColors.surface,
        title: const Row(
          children: [
            Icon(Icons.check_circle, color: AppColors.success, size: 28),
            SizedBox(width: 10),
            Text('Order Confirmed!'),
          ],
        ),
        content: Column(
          mainAxisSize: MainAxisSize.min,
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text('Order Number: ${res.orderNumber}', style: const TextStyle(fontWeight: FontWeight.bold)),
            const SizedBox(height: 6),
            Text('Tracking: ${res.trackingNumber}', style: const TextStyle(color: AppColors.primary, fontWeight: FontWeight.bold)),
            const SizedBox(height: 6),
            Text('NF-e access key: ${res.nfeAccessKey}', style: AppTypography.caption),
            const SizedBox(height: 12),
            Container(
              padding: const EdgeInsets.all(12),
              decoration: BoxDecoration(
                color: AppColors.surfaceOverlay,
                borderRadius: BorderRadius.circular(8),
              ),
              child: Column(
                children: [
                  const Icon(Icons.qr_code_2, size: 64, color: AppColors.primary),
                  const SizedBox(height: 6),
                  Text('Payment stays inside the checkout saga. No bank PIX was sent.', style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold)),
                ],
              ),
            ),
          ],
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(ctx),
            child: const Text('Close'),
          ),
          ElevatedButton.icon(
            style: ElevatedButton.styleFrom(backgroundColor: AppColors.primary),
            icon: const Icon(Icons.view_in_ar, size: 16),
            label: const Text('Track My Delivery'),
            onPressed: () {
              Navigator.pop(ctx);
              _showCustomerTracking(res.trackingNumber);
            },
          ),
        ],
      ),
    );
  }

Future<void> _showCustomerTracking(String trackingNumber) async {
    final tracking = await _api.tracking.getCustomerTracking(trackingNumber);
    if (!mounted) return;
    await showDialog<void>(
      context: context,
      builder: (ctx) => AlertDialog(
        title: const Text('My Delivery'),
        content: Text(
          tracking == null
              ? 'Tracking is unavailable for this account.'
              : 'Tracking: ${tracking['trackingNumber']}\nStatus: ${tracking['status']}\nRecipient PIN: ${tracking['deliveryVerificationCode']}',
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(ctx),
            child: const Text('Close'),
          ),
        ],
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final tenant = TenantController.instance.currentTenant;

    return Scaffold(
      backgroundColor: AppColors.background,
      body: _isLoading
          ? const Center(child: CircularProgressIndicator(color: AppColors.primary))
          : RefreshIndicator(
              onRefresh: _loadStorefrontData,
              child: SingleChildScrollView(
                physics: const AlwaysScrollableScrollPhysics(),
                padding: const EdgeInsets.all(24),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    _buildHeroBanner(tenant),
                    const SizedBox(height: 24),
                    Wrap(
                      alignment: WrapAlignment.spaceBetween,
                      crossAxisAlignment: WrapCrossAlignment.center,
                      spacing: 8,
                      runSpacing: 4,
                      children: [
                        Text('Catalog Hardware & Devices', style: AppTypography.h3),
                        Text('${_products.length} Products Available', style: AppTypography.caption.copyWith(color: AppColors.textMuted)),
                      ],
                    ),
                    const SizedBox(height: 16),
                    _buildProductsGrid(),
                  ],
                ),
              ),
            ),
      floatingActionButton: _cartTotalItems > 0
          ? FloatingActionButton.extended(
              backgroundColor: AppColors.primary,
              foregroundColor: Colors.white,
              icon: const Icon(Icons.shopping_cart),
              label: Text('Cart ($_cartTotalItems) • ${_formatBrl(_cartSubtotal)}'),
              onPressed: _openCheckoutSheet,
            )
          : null,
    );
  }

  Widget _buildHeroBanner(TenantModel tenant) {
    return Container(
      width: double.infinity,
      padding: const EdgeInsets.all(28),
      decoration: BoxDecoration(
        gradient: LinearGradient(
          colors: [
            AppColors.primary.withValues(alpha: 0.85),
            const Color(0xFF1E1B4B),
          ],
          begin: Alignment.topLeft,
          end: Alignment.bottomRight,
        ),
        borderRadius: BorderRadius.circular(16),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            children: [
              Flexible(
                child: Container(
                  padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
                  decoration: BoxDecoration(
                    color: Colors.white.withValues(alpha: 0.2),
                    borderRadius: BorderRadius.circular(6),
                  ),
                  child: Text(
                    '${tenant.name.toUpperCase()} FLAGSHIP STORE',
                    overflow: TextOverflow.ellipsis,
                    style: const TextStyle(fontSize: 10, fontWeight: FontWeight.bold, color: Colors.white),
                  ),
                ),
              ),
            ],
          ),
          const SizedBox(height: 12),
          const Text(
            'Enterprise Hardware & Logistics Telemetry',
            style: TextStyle(fontSize: 24, fontWeight: FontWeight.bold, color: Colors.white),
          ),
          const SizedBox(height: 6),
          const Text(
            'Instant interstate delivery via Loggi, Total Express, and Sequoia with live 3D tracking.',
            style: TextStyle(color: Colors.white70, fontSize: 13),
          ),
        ],
      ),
    );
  }

  Widget _buildProductsGrid() {
    return LayoutBuilder(
      builder: (context, constraints) {
        final isMobile = constraints.maxWidth < 650;
        final cardWidth = isMobile ? constraints.maxWidth : (constraints.maxWidth - 24) / 3;

        return Wrap(
          spacing: 12,
          runSpacing: 12,
          children: _products.map((p) {
            return Container(
              width: cardWidth,
              padding: const EdgeInsets.all(18),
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
                      Text(p.brand.toUpperCase(), style: AppTypography.caption.copyWith(color: AppColors.primary, fontWeight: FontWeight.bold)),
                      Text(
                        p.availableStock > 0 ? '${p.availableStock} in stock' : 'Out of stock',
                        style: TextStyle(
                          fontSize: 10,
                          color: p.availableStock > 0 ? AppColors.success : AppColors.error,
                          fontWeight: FontWeight.bold,
                        ),
                      ),
                    ],
                  ),
                  const SizedBox(height: 8),
                  Text(p.name, style: AppTypography.h3.copyWith(fontSize: 15)),
                  const SizedBox(height: 4),
                  if (p.description != null)
                    Text(
                      p.description!,
                      style: AppTypography.caption.copyWith(color: AppColors.textMuted),
                      maxLines: 2,
                      overflow: TextOverflow.ellipsis,
                    ),
                  const SizedBox(height: 14),
                  Row(
                    mainAxisAlignment: MainAxisAlignment.spaceBetween,
                    children: [
                      Text(_formatBrl(p.price), style: AppTypography.h2.copyWith(color: AppColors.primary, fontSize: 18)),
                      ElevatedButton.icon(
                        style: ElevatedButton.styleFrom(
                          backgroundColor: AppColors.primary,
                          foregroundColor: Colors.white,
                          padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 8),
                        ),
                        icon: const Icon(Icons.add_shopping_cart, size: 14),
                        label: const Text('Add to Cart', style: TextStyle(fontSize: 11)),
                        onPressed: p.availableStock > 0 ? () => _addToCart(p) : null,
                      ),
                    ],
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
