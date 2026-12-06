import 'package:open_ecommerce_front/domains/administration/data/services/database_api.dart';
import 'package:flutter/material.dart';
import 'package:http/http.dart' as http;
import '../../../core/models/stock_model.dart';
import 'package:open_ecommerce_front/domains/stock/data/stock_api.dart';
import '../../../core/theme/app_colors.dart';
import '../../../core/theme/app_typography.dart';
import '../../../core/theme/app_theme.dart';
import '../../../shared/components/accessible_tab_strip.dart';

class InventoryScreen extends StatefulWidget {
  const InventoryScreen({super.key});

  @override
  State<InventoryScreen> createState() => _InventoryScreenState();
}

class _InventoryScreenState extends State<InventoryScreen> with SingleTickerProviderStateMixin {
  final StockApi _api = StockApi();
  StockCatalogSummaryModel? _summary;
  bool _isLoading = true;
  String _selectedBrandFilter = 'All';
  String _searchQuery = '';
  late TabController _tabController;

  @override
  void initState() {
    super.initState();
    _tabController = TabController(length: 3, vsync: this);
    ThemeController.mode.addListener(_onThemeChanged);
    _loadCatalog();
  }

  @override
  void dispose() {
    _tabController.dispose();
    ThemeController.mode.removeListener(_onThemeChanged);
    super.dispose();
  }

  void _onThemeChanged() {
    if (mounted) setState(() {});
  }

  Future<void> _loadCatalog() async {
    setState(() => _isLoading = true);
    final summary = await _api.catalog.getStockCatalog();
    if (mounted) {
      setState(() {
        _summary = summary;
        _isLoading = false;
      });
    }
  }

  Future<void> _adjustStock(String productId, int delta) async {
    final updated = await _api.catalog.adjustStock(productId, delta);
    if (updated != null && mounted) {
      setState(() => _summary = updated);
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          backgroundColor: delta > 0 ? AppColors.success : AppColors.warning,
          content: Text(
            delta > 0
                ? 'Stock replenished: +$delta units committed to inventory'
                : 'Stock decremented: $delta units removed from inventory',
          ),
          duration: const Duration(seconds: 2),
        ),
      );
    }
  }

  Future<void> _triggerDigitalTwinStockBurst() async {
    try {
      final res = await http.post(
        Uri.parse('http://localhost:5050/api/seed-stock'),
        headers: {'Content-Type': 'application/json'},
      );
      if (res.statusCode == 200 && mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(
            backgroundColor: AppColors.primary,
            content: Text('⚡ Digital Twin Simulator: Injected +75 Hardware Stock Units into Warehouse!'),
            duration: Duration(seconds: 2),
          ),
        );
        await _loadCatalog();
      }
    } catch (_) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(
            backgroundColor: AppColors.error,
            content: Text('Digital Twin simulator offline on port 5050.'),
          ),
        );
      }
    }
  }

  String _formatBrl(double val) {
    final parts = val.toStringAsFixed(2).split('.');
    final intPart = parts[0].replaceAllMapped(
      RegExp(r'(\d{1,3})(?=(\d{3})+(?!\d))'),
      (Match m) => '${m[1]}.',
    );
    return 'R\$ $intPart,${parts[1]}';
  }

  @override
  Widget build(BuildContext context) {
    final isDark = AppColors.isDark;

    return Scaffold(
      backgroundColor: AppColors.background,
      body: _isLoading
          ? const Center(child: CircularProgressIndicator(color: AppColors.primary))
          : RefreshIndicator(
              onRefresh: _loadCatalog,
              color: AppColors.primary,
              child: SingleChildScrollView(
                physics: const AlwaysScrollableScrollPhysics(),
                padding: const EdgeInsets.all(20),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    _buildHeader(isDark),
                    const SizedBox(height: 18),
                    _buildMetricsRow(isDark),
                    const SizedBox(height: 20),
                    if (_summary == null || _summary!.products.isEmpty)
                      _buildEmptyState(isDark)
                    else ...[
                      _buildTabsBar(isDark),
                      const SizedBox(height: 16),
                      SizedBox(
                        height: 700,
                        child: TabBarView(
                          controller: _tabController,
                          children: [
                            _buildCatalogTab(isDark),
                            _buildHubAllocationTab(isDark),
                            _buildRestockOrdersTab(isDark),
                          ],
                        ),
                      ),
                    ],
                  ],
                ),
              ),
            ),
    );
  }

  Widget _buildHeader(bool isDark) {
    return LayoutBuilder(
      builder: (context, constraints) {
        final isMobile = constraints.maxWidth < 650;
        return Row(
          mainAxisAlignment: MainAxisAlignment.spaceBetween,
          crossAxisAlignment: isMobile ? CrossAxisAlignment.start : CrossAxisAlignment.center,
          children: [
            Expanded(
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Row(
                    children: [
                      Icon(Icons.inventory_2, color: AppColors.primary, size: 26),
                      const SizedBox(width: 8),
                      Text('Warehouse & Stock', style: AppTypography.h2),
                      const SizedBox(width: 10),
                      Container(
                        padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 2),
                        decoration: BoxDecoration(
                          color: AppColors.success.withValues(alpha: 0.15),
                          borderRadius: BorderRadius.circular(6),
                          border: Border.all(color: AppColors.success.withValues(alpha: 0.4)),
                        ),
                        child: const Text(
                          'POSTGRESQL LIVE',
                          style: TextStyle(
                            fontSize: 10,
                            fontWeight: FontWeight.bold,
                            color: AppColors.success,
                          ),
                        ),
                      ),
                    ],
                  ),
                  const SizedBox(height: 4),
                  Text(
                    'Real-time physical inventory, saga reservations, and multi-hub allocations.',
                    style: AppTypography.bodySmall,
                  ),
                ],
              ),
            ),
            Row(
              mainAxisSize: MainAxisSize.min,
              children: [
                OutlinedButton.icon(
                  icon: const Icon(Icons.flash_on, size: 16),
                  label: Text(isMobile ? 'Burst' : '+ Stock Burst'),
                  style: OutlinedButton.styleFrom(
                    foregroundColor: AppColors.primary,
                    side: const BorderSide(color: AppColors.primary),
                  ),
                  onPressed: _triggerDigitalTwinStockBurst,
                ),
                const SizedBox(width: 8),
                IconButton(
                  icon: const Icon(Icons.refresh, size: 20),
                  tooltip: 'Refresh Inventory',
                  onPressed: _loadCatalog,
                ),
              ],
            ),
          ],
        );
      },
    );
  }

  Widget _buildMetricsRow(bool isDark) {
    final summary = _summary;
    final totalUnits = summary?.totalInventoryUnits ?? 0;
    final reservedUnits = summary?.totalReservedUnits ?? 0;
    final availableUnits = summary?.totalAvailableUnits ?? 0;
    final totalValue = summary?.totalCatalogValueBrl ?? 0.0;

    return LayoutBuilder(
      builder: (context, constraints) {
        final isMobile = constraints.maxWidth < 750;
        final cardWidth = isMobile ? (constraints.maxWidth - 12) / 2 : (constraints.maxWidth - 36) / 4;

        return Wrap(
          spacing: 12,
          runSpacing: 12,
          children: [
            _buildMetricCard('Total Units in Stock', '$totalUnits', 'Physical units across all hubs', Icons.inventory_2, AppColors.primary, cardWidth, isDark),
            _buildMetricCard('Saga Reservations', '$reservedUnits', 'Units locked in checkout sagas', Icons.lock_clock, AppColors.warning, cardWidth, isDark),
            _buildMetricCard('Available for Sale', '$availableUnits', 'Ready for immediate dispatch', Icons.check_circle_outline, AppColors.success, cardWidth, isDark),
            _buildMetricCard('Inventory Valuation', _formatBrl(totalValue), 'Total procurement catalog value', Icons.monetization_on_outlined, const Color(0xFF6366F1), cardWidth, isDark),
          ],
        );
      },
    );
  }

  Widget _buildMetricCard(
    String label,
    String value,
    String caption,
    IconData icon,
    Color color,
    double width,
    bool isDark,
  ) {
    return Container(
      width: width,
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
            mainAxisAlignment: MainAxisAlignment.spaceBetween,
            children: [
              Text(label, style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold)),
              Icon(icon, size: 18, color: color),
            ],
          ),
          const SizedBox(height: 8),
          Text(value, style: AppTypography.h3.copyWith(color: color, fontSize: 20)),
          const SizedBox(height: 4),
          Text(caption, style: AppTypography.caption.copyWith(color: AppColors.textMuted, fontSize: 10), maxLines: 1, overflow: TextOverflow.ellipsis),
        ],
      ),
    );
  }

  Widget _buildTabsBar(bool isDark) {
    return AccessibleTabStrip(
      controller: _tabController,
      tabs: const [
        AccessibleTabItem(icon: Icons.list_alt, label: 'Catalog & SKU Stock'),
        AccessibleTabItem(icon: Icons.warehouse, label: 'Distribution Hubs (CD)'),
        AccessibleTabItem(icon: Icons.local_shipping_outlined, label: 'Restock Pipeline'),
      ],
    );
  }

  Widget _buildCatalogTab(bool isDark) {
    final products = _summary?.products ?? [];
    final brands = ['All', ...{...products.map((p) => p.brand)}];

    final filtered = products.where((p) {
      final matchesBrand = _selectedBrandFilter == 'All' || p.brand == _selectedBrandFilter;
      final matchesSearch = _searchQuery.isEmpty ||
          p.name.toLowerCase().contains(_searchQuery.toLowerCase()) ||
          (p.sku?.toLowerCase().contains(_searchQuery.toLowerCase()) ?? false) ||
          p.ean.contains(_searchQuery);
      return matchesBrand && matchesSearch;
    }).toList();

    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Row(
          children: [
            Expanded(
              child: TextField(
                decoration: InputDecoration(
                  hintText: 'Search by Product Name, SKU (e.g. MBP-M3, ZBR-TC52X), or EAN barcode...',
                  prefixIcon: const Icon(Icons.search, size: 18),
                  contentPadding: const EdgeInsets.symmetric(horizontal: 14, vertical: 10),
                  border: OutlineInputBorder(borderRadius: BorderRadius.circular(8)),
                ),
                onChanged: (val) => setState(() => _searchQuery = val),
              ),
            ),
          ],
        ),
        const SizedBox(height: 12),
        SingleChildScrollView(
          scrollDirection: Axis.horizontal,
          child: Row(
            children: brands.map((b) {
              final isSelected = _selectedBrandFilter == b;
              return Padding(
                padding: const EdgeInsets.only(right: 8),
                child: ChoiceChip(
                  label: Text(b),
                  selected: isSelected,
                  onSelected: (_) => setState(() => _selectedBrandFilter = b),
                  selectedColor: AppColors.primary.withValues(alpha: 0.2),
                  labelStyle: TextStyle(
                    fontSize: 12,
                    fontWeight: isSelected ? FontWeight.bold : FontWeight.normal,
                    color: isSelected ? AppColors.primary : null,
                  ),
                ),
              );
            }).toList(),
          ),
        ),
        const SizedBox(height: 14),
        Expanded(
          child: ListView.separated(
            itemCount: filtered.length,
            separatorBuilder: (context, index) => const SizedBox(height: 10),
            itemBuilder: (context, idx) {
              final p = filtered[idx];
              final availPct = p.stockUnitCount > 0 ? (p.availableStock / p.stockUnitCount).clamp(0.0, 1.0) : 0.0;

              return Container(
                padding: const EdgeInsets.all(16),
                decoration: BoxDecoration(
                  color: AppColors.surface,
                  borderRadius: BorderRadius.circular(10),
                  border: Border.all(color: AppColors.border),
                ),
                child: Row(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Container(
                      width: 44,
                      height: 44,
                      decoration: BoxDecoration(
                        color: AppColors.primary.withValues(alpha: 0.1),
                        borderRadius: BorderRadius.circular(8),
                      ),
                      child: const Icon(Icons.devices, color: AppColors.primary, size: 22),
                    ),
                    const SizedBox(width: 14),
                    Expanded(
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          Row(
                            children: [
                              Text(p.brand.toUpperCase(), style: AppTypography.caption.copyWith(color: AppColors.primary, fontWeight: FontWeight.bold)),
                              const SizedBox(width: 8),
                              Container(
                                padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 2),
                                decoration: BoxDecoration(
                                  color: AppColors.surfaceOverlay,
                                  borderRadius: BorderRadius.circular(4),
                                ),
                                child: Text('SKU: ${p.sku ?? "N/A"}', style: AppTypography.caption.copyWith(fontSize: 10)),
                              ),
                              const SizedBox(width: 6),
                              Container(
                                padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 2),
                                decoration: BoxDecoration(
                                  color: AppColors.surfaceOverlay,
                                  borderRadius: BorderRadius.circular(4),
                                ),
                                child: Text('EAN: ${p.ean}', style: AppTypography.caption.copyWith(fontSize: 10)),
                              ),
                            ],
                          ),
                          const SizedBox(height: 6),
                          Text(p.name, style: AppTypography.h3.copyWith(fontSize: 15)),
                          if (p.description != null) ...[
                            const SizedBox(height: 4),
                            Text(p.description!, style: AppTypography.bodySmall.copyWith(color: AppColors.textMuted, fontSize: 11), maxLines: 2, overflow: TextOverflow.ellipsis),
                          ],
                          const SizedBox(height: 10),
                          Row(
                            children: [
                              Expanded(
                                child: Column(
                                  crossAxisAlignment: CrossAxisAlignment.start,
                                  children: [
                                    Row(
                                      mainAxisAlignment: MainAxisAlignment.spaceBetween,
                                      children: [
                                        Text('Available: ${p.availableStock} / Total: ${p.stockUnitCount} units', style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold)),
                                        Text('Reserved: ${p.reservedUnitCount}', style: AppTypography.caption.copyWith(color: AppColors.warning)),
                                      ],
                                    ),
                                    const SizedBox(height: 4),
                                    LinearProgressIndicator(
                                      value: availPct,
                                      backgroundColor: AppColors.warning.withValues(alpha: 0.3),
                                      valueColor: const AlwaysStoppedAnimation<Color>(AppColors.success),
                                      borderRadius: BorderRadius.circular(4),
                                      minHeight: 6,
                                    ),
                                  ],
                                ),
                              ),
                              const SizedBox(width: 20),
                              Text(_formatBrl(p.price), style: AppTypography.h3.copyWith(color: AppColors.primary, fontSize: 16)),
                            ],
                          ),
                        ],
                      ),
                    ),
                    const SizedBox(width: 14),
                    Column(
                      children: [
                        ElevatedButton(
                          style: ElevatedButton.styleFrom(
                            backgroundColor: AppColors.success,
                            foregroundColor: Colors.white,
                            padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 6),
                            visualDensity: VisualDensity.compact,
                          ),
                          onPressed: () => _adjustStock(p.id, 10),
                          child: const Text('+10 Restock', style: TextStyle(fontSize: 11)),
                        ),
                        const SizedBox(height: 6),
                        OutlinedButton(
                          style: OutlinedButton.styleFrom(
                            foregroundColor: AppColors.warning,
                            side: const BorderSide(color: AppColors.warning),
                            padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 6),
                            visualDensity: VisualDensity.compact,
                          ),
                          onPressed: p.availableStock >= 5 ? () => _adjustStock(p.id, -5) : null,
                          child: const Text('-5 Dispatch', style: TextStyle(fontSize: 11)),
                        ),
                      ],
                    ),
                  ],
                ),
              );
            },
          ),
        ),
      ],
    );
  }

  Widget _buildHubAllocationTab(bool isDark) {
    final summary = _summary;
    final totalUnits = summary?.totalInventoryUnits ?? 0;

    final hubs = [
      {'code': 'CD-01-SP', 'name': 'Mega-Hub Mooca/Brás', 'city': 'São Paulo - SP', 'ratio': 0.60, 'capacity': 50000, 'doors': 24, 'color': const Color(0xFF6366F1)},
      {'code': 'CD-02-CPQ', 'name': 'CD Regional Campinas (Anhanguera)', 'city': 'Campinas - SP', 'ratio': 0.25, 'capacity': 35000, 'doors': 18, 'color': const Color(0xFF3B82F6)},
      {'code': 'CD-03-GRU', 'name': 'Terminal Aéreo Cargo Guarulhos', 'city': 'Guarulhos - SP', 'ratio': 0.15, 'capacity': 25000, 'doors': 14, 'color': const Color(0xFF10B981)},
    ];

    return ListView(
      children: hubs.map((h) {
        final ratio = h['ratio'] as double;
        final allocatedUnits = (totalUnits * ratio).round();
        final capacity = h['capacity'] as int;
        final utilPct = capacity > 0 ? (allocatedUnits / capacity).clamp(0.0, 1.0) : 0.0;
        final color = h['color'] as Color;

        return Container(
          margin: const EdgeInsets.only(bottom: 14),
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
                  Row(
                    children: [
                      Container(
                        padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
                        decoration: BoxDecoration(
                          color: color.withValues(alpha: 0.15),
                          borderRadius: BorderRadius.circular(6),
                          border: Border.all(color: color.withValues(alpha: 0.5)),
                        ),
                        child: Text(h['code'] as String, style: TextStyle(color: color, fontWeight: FontWeight.bold, fontSize: 11)),
                      ),
                      const SizedBox(width: 10),
                      Text(h['name'] as String, style: AppTypography.h3.copyWith(fontSize: 15)),
                    ],
                  ),
                  Text(h['city'] as String, style: AppTypography.caption.copyWith(color: AppColors.textMuted)),
                ],
              ),
              const SizedBox(height: 12),
              Row(
                mainAxisAlignment: MainAxisAlignment.spaceBetween,
                children: [
                  Text('Allocated Stock: $allocatedUnits units (${(ratio * 100).toInt()}%)', style: AppTypography.bodySmall.copyWith(fontWeight: FontWeight.bold)),
                  Text('Hub Capacity: $allocatedUnits / $capacity units (${(utilPct * 100).toStringAsFixed(1)}% full)', style: AppTypography.caption.copyWith(color: AppColors.textMuted)),
                ],
              ),
              const SizedBox(height: 6),
              LinearProgressIndicator(
                value: utilPct,
                backgroundColor: isDark ? const Color(0xFF1E293B) : const Color(0xFFE2E8F0),
                valueColor: AlwaysStoppedAnimation<Color>(color),
                borderRadius: BorderRadius.circular(4),
                minHeight: 8,
              ),
              const SizedBox(height: 10),
              Row(
                children: [
                  Icon(Icons.meeting_room_outlined, size: 14, color: AppColors.textMuted),
                  const SizedBox(width: 4),
                  Text('Active Dock Doors: ${h['doors']}', style: AppTypography.caption),
                  const SizedBox(width: 18),
                  Icon(Icons.speed, size: 14, color: AppColors.textMuted),
                  const SizedBox(width: 4),
                  Text('Throughput: ~${(allocatedUnits / 8).round()} units/hr', style: AppTypography.caption),
                ],
              ),
            ],
          ),
        );
      }).toList(),
    );
  }

  Widget _buildRestockOrdersTab(bool isDark) {
    final restocks = _summary?.restockOrders ?? [];

    if (restocks.isEmpty) {
      return Center(
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            Icon(Icons.inbox_outlined, size: 40, color: AppColors.textMuted),
            const SizedBox(height: 8),
            Text('No Restock Orders Pending', style: AppTypography.h3),
            const SizedBox(height: 4),
            Text('All supplier purchase demands fulfilled.', style: AppTypography.caption),
          ],
        ),
      );
    }

    return ListView.separated(
      itemCount: restocks.length,
      separatorBuilder: (context, index) => const SizedBox(height: 10),
      itemBuilder: (context, idx) {
        final r = restocks[idx];
        return Container(
          padding: const EdgeInsets.all(16),
          decoration: BoxDecoration(
            color: AppColors.surface,
            borderRadius: BorderRadius.circular(10),
            border: Border.all(color: AppColors.border),
          ),
          child: Row(
            mainAxisAlignment: MainAxisAlignment.spaceBetween,
            children: [
              Row(
                children: [
                  Container(
                    width: 38,
                    height: 38,
                    decoration: BoxDecoration(
                      color: AppColors.success.withValues(alpha: 0.15),
                      borderRadius: BorderRadius.circular(8),
                    ),
                    child: const Icon(Icons.assignment_turned_in, color: AppColors.success, size: 20),
                  ),
                  const SizedBox(width: 12),
                  Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Row(
                        children: [
                          Text('RESTOCK #${r.id.substring(0, 8).toUpperCase()}', style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold)),
                          const SizedBox(width: 8),
                          Container(
                            padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 2),
                            decoration: BoxDecoration(
                              color: AppColors.success.withValues(alpha: 0.15),
                              borderRadius: BorderRadius.circular(4),
                            ),
                            child: Text(r.status, style: const TextStyle(fontSize: 10, color: AppColors.success, fontWeight: FontWeight.bold)),
                          ),
                        ],
                      ),
                      const SizedBox(height: 4),
                      Text('${r.itemsCount} Items Line • Placed ${r.createdAt.day}/${r.createdAt.month}/${r.createdAt.year}', style: AppTypography.caption.copyWith(color: AppColors.textMuted)),
                    ],
                  ),
                ],
              ),
              Text(_formatBrl(r.totalExpectedCost), style: AppTypography.h3.copyWith(color: AppColors.primary, fontSize: 16)),
            ],
          ),
        );
      },
    );
  }

  Widget _buildEmptyState(bool isDark) {
    return Container(
      padding: const EdgeInsets.all(36),
      decoration: BoxDecoration(
        color: AppColors.surface,
        borderRadius: BorderRadius.circular(14),
        border: Border.all(color: AppColors.border),
      ),
      child: Center(
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            Icon(Icons.inventory_2_outlined, size: 54, color: AppColors.textMuted),
            const SizedBox(height: 14),
            Text('Zero Catalog Stock Records', style: AppTypography.h3),
            const SizedBox(height: 6),
            Text(
              'Physical stock database is currently clean (zero items). Click below to seed enterprise SKUs and replenishment streams.',
              style: AppTypography.bodySmall,
              textAlign: TextAlign.center,
            ),
            const SizedBox(height: 20),
            ElevatedButton.icon(
              style: ElevatedButton.styleFrom(
                backgroundColor: AppColors.primary,
                foregroundColor: Colors.white,
                padding: const EdgeInsets.symmetric(horizontal: 20, vertical: 12),
              ),
              icon: const Icon(Icons.dataset_linked, size: 18),
              label: const Text('Seed Enterprise Stock Data'),
              onPressed: () async {
                setState(() => _isLoading = true);
                await DatabaseApi(transport: _api.transport).seedEnterpriseData();
                await _loadCatalog();
              },
            ),
          ],
        ),
      ),
    );
  }
}
