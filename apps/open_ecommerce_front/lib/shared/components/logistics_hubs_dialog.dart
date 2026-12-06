import 'package:flutter/material.dart';
import '../../core/models/logistics_hub_model.dart';
import 'package:open_ecommerce_front/domains/shipping/data/shipping_api.dart';
import '../../core/theme/app_colors.dart';
import '../../core/theme/app_typography.dart';
import 'status_badge.dart';

class LogisticsHubsDialog extends StatefulWidget {
  final ShippingApi apiClient;
  final ValueChanged<LogisticsHubModel>? onHubSelected;

  const LogisticsHubsDialog({
    super.key,
    required this.apiClient,
    this.onHubSelected,
  });

  static Future<void> show(
    BuildContext context,
    ShippingApi apiClient, {
    ValueChanged<LogisticsHubModel>? onHubSelected,
  }) {
    return showDialog(
      context: context,
      barrierColor: Colors.black.withValues(alpha: 0.75),
      builder: (_) => LogisticsHubsDialog(
        apiClient: apiClient,
        onHubSelected: onHubSelected,
      ),
    );
  }

  @override
  State<LogisticsHubsDialog> createState() => _LogisticsHubsDialogState();
}

class _LogisticsHubsDialogState extends State<LogisticsHubsDialog> {
  List<LogisticsHubModel> _hubs = [];
  bool _isLoading = true;
  String _selectedType = 'All';
  String _searchQuery = '';

  @override
  void initState() {
    super.initState();
    _loadHubs();
  }

  Future<void> _loadHubs() async {
    setState(() => _isLoading = true);
    final data = await widget.apiClient.hubs.getLogisticsHubs();
    if (mounted) {
      setState(() {
        _hubs = data;
        _isLoading = false;
      });
    }
  }

  List<LogisticsHubModel> get _filteredHubs {
    return _hubs.where((h) {
      final matchesType = _selectedType == 'All' || h.type.toLowerCase() == _selectedType.toLowerCase();
      final matchesSearch = _searchQuery.isEmpty ||
          h.code.toLowerCase().contains(_searchQuery.toLowerCase()) ||
          h.name.toLowerCase().contains(_searchQuery.toLowerCase()) ||
          h.city.toLowerCase().contains(_searchQuery.toLowerCase());
      return matchesType && matchesSearch;
    }).toList();
  }

  int get _totalCapacity => _hubs.fold(0, (sum, h) => sum + h.capacityUnits);
  int get _totalInventory => _hubs.fold(0, (sum, h) => sum + h.currentInventoryUnits);
  int get _totalActiveDocks => _hubs.fold(0, (sum, h) => sum + h.activeDockDoors);
  int get _totalDocks => _hubs.fold(0, (sum, h) => sum + h.totalDockDoors);
  int get _totalFleet => _hubs.fold(0, (sum, h) => sum + h.assignedFleetCount);

  void _openRegisterDialog() {
    final codeCtrl = TextEditingController(text: 'CD-04-VAL');
    final nameCtrl = TextEditingController(text: 'Hub Logístico Vale do Paraíba');
    String selectedType = 'DistributionCenter';
    final cityCtrl = TextEditingController(text: 'São José dos Campos');
    final streetCtrl = TextEditingController(text: 'Rod. Presidente Dutra, km 145');
    final numberCtrl = TextEditingController(text: '2000');
    final capacityCtrl = TextEditingController(text: '30000');
    final docksCtrl = TextEditingController(text: '16');
    final fleetCtrl = TextEditingController(text: '20');
    final throughputCtrl = TextEditingController(text: '850');
    final radiusCtrl = TextEditingController(text: '40');

    showDialog(
      context: context,
      builder: (ctx) => AlertDialog(
        backgroundColor: AppColors.surface,
        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(14)),
        title: Row(
          children: [
            const Icon(Icons.add_business, color: AppColors.primary, size: 22),
            const SizedBox(width: 10),
            Text('Register New Logistics Hub', style: AppTypography.h3),
          ],
        ),
        content: SizedBox(
          width: 520,
          child: SingleChildScrollView(
            child: Column(
              mainAxisSize: MainAxisSize.min,
              children: [
                Row(
                  children: [
                    Expanded(
                      flex: 2,
                      child: TextField(
                        controller: codeCtrl,
                        decoration: const InputDecoration(labelText: 'Hub Code (e.g. CD-04)'),
                      ),
                    ),
                    const SizedBox(width: 12),
                    Expanded(
                      flex: 3,
                      child: DropdownButtonFormField<String>(
                        initialValue: selectedType,
                        decoration: const InputDecoration(labelText: 'Hub Type'),
                        items: const [
                          DropdownMenuItem(value: 'DistributionCenter', child: Text('Distribution Center')),
                          DropdownMenuItem(value: 'CrossDocking', child: Text('Cross-Docking')),
                          DropdownMenuItem(value: 'AirCargoHub', child: Text('Air Cargo Hub')),
                        ],
                        onChanged: (val) => selectedType = val ?? selectedType,
                      ),
                    ),
                  ],
                ),
                const SizedBox(height: 12),
                TextField(controller: nameCtrl, decoration: const InputDecoration(labelText: 'Facility Name')),
                const SizedBox(height: 12),
                Row(
                  children: [
                    Expanded(flex: 3, child: TextField(controller: streetCtrl, decoration: const InputDecoration(labelText: 'Street / Highway'))),
                    const SizedBox(width: 8),
                    Expanded(flex: 1, child: TextField(controller: numberCtrl, decoration: const InputDecoration(labelText: 'Number'))),
                    const SizedBox(width: 8),
                    Expanded(flex: 2, child: TextField(controller: cityCtrl, decoration: const InputDecoration(labelText: 'City'))),
                  ],
                ),
                const SizedBox(height: 12),
                Row(
                  children: [
                    Expanded(child: TextField(controller: capacityCtrl, keyboardType: TextInputType.number, decoration: const InputDecoration(labelText: 'Max Capacity (Units)'))),
                    const SizedBox(width: 8),
                    Expanded(child: TextField(controller: docksCtrl, keyboardType: TextInputType.number, decoration: const InputDecoration(labelText: 'Total Dock Doors'))),
                    const SizedBox(width: 8),
                    Expanded(child: TextField(controller: fleetCtrl, keyboardType: TextInputType.number, decoration: const InputDecoration(labelText: 'Fleet Count'))),
                  ],
                ),
                const SizedBox(height: 12),
                Row(
                  children: [
                    Expanded(child: TextField(controller: throughputCtrl, keyboardType: TextInputType.number, decoration: const InputDecoration(labelText: 'Throughput (pkgs/h)'))),
                    const SizedBox(width: 8),
                    Expanded(child: TextField(controller: radiusCtrl, keyboardType: TextInputType.number, decoration: const InputDecoration(labelText: 'Coverage Radius (km)'))),
                  ],
                ),
              ],
            ),
          ),
        ),
        actions: [
          TextButton(onPressed: () => Navigator.pop(ctx), child: const Text('Cancel')),
          ElevatedButton(
            style: ElevatedButton.styleFrom(backgroundColor: AppColors.primary, foregroundColor: Colors.white),
            onPressed: () async {
              final newHubData = {
                'code': codeCtrl.text.trim(),
                'name': nameCtrl.text.trim(),
                'type': selectedType,
                'street': streetCtrl.text.trim(),
                'number': numberCtrl.text.trim(),
                'neighborhood': 'Distrito Industrial',
                'city': cityCtrl.text.trim(),
                'state': 'SP',
                'postalCode': '12200-000',
                'latitude': -23.1896,
                'longitude': -45.8841,
                'capacityUnits': int.tryParse(capacityCtrl.text) ?? 20000,
                'currentInventoryUnits': (int.tryParse(capacityCtrl.text) ?? 20000) ~/ 3,
                'totalDockDoors': int.tryParse(docksCtrl.text) ?? 12,
                'activeDockDoors': (int.tryParse(docksCtrl.text) ?? 12) ~/ 2,
                'assignedFleetCount': int.tryParse(fleetCtrl.text) ?? 15,
                'throughputPerHour': int.tryParse(throughputCtrl.text) ?? 600,
                'coverageRadiusKm': double.tryParse(radiusCtrl.text) ?? 35.0,
              };
              Navigator.pop(ctx);
              await widget.apiClient.hubs.createLogisticsHub(newHubData);
              await _loadHubs();
            },
            child: const Text('Register Facility'),
          ),
        ],
      ),
    );
  }

  void _openEditMetricsDialog(LogisticsHubModel hub) {
    int currentUnits = hub.currentInventoryUnits;
    int activeDocks = hub.activeDockDoors;
    String status = hub.status;

    showDialog(
      context: context,
      builder: (ctx) => StatefulBuilder(
        builder: (ctx, setDialogState) => AlertDialog(
          backgroundColor: AppColors.surface,
          shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(14)),
          title: Row(
            children: [
              const Icon(Icons.tune, color: AppColors.primary, size: 22),
              const SizedBox(width: 10),
              Expanded(
                child: Text('Operational Metrics: ${hub.code}', style: AppTypography.h3),
              ),
            ],
          ),
          content: SizedBox(
            width: 440,
            child: Column(
              mainAxisSize: MainAxisSize.min,
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(hub.name, style: AppTypography.bodySmall.copyWith(color: AppColors.textMuted)),
                const SizedBox(height: 16),
                Row(
                  mainAxisAlignment: MainAxisAlignment.spaceBetween,
                  children: [
                    Text('Active Dock Doors ($activeDocks / ${hub.totalDockDoors})', style: AppTypography.bodyMedium),
                    Text('$activeDocks Docks', style: AppTypography.mono.copyWith(fontWeight: FontWeight.bold, color: AppColors.primaryHover)),
                  ],
                ),
                Slider(
                  value: activeDocks.toDouble(),
                  min: 0,
                  max: hub.totalDockDoors.toDouble(),
                  divisions: hub.totalDockDoors,
                  activeColor: AppColors.primary,
                  onChanged: (val) => setDialogState(() => activeDocks = val.toInt()),
                ),
                const SizedBox(height: 12),
                Row(
                  mainAxisAlignment: MainAxisAlignment.spaceBetween,
                  children: [
                    Text('Storage Utilization ($currentUnits / ${hub.capacityUnits})', style: AppTypography.bodyMedium),
                    Text('${(currentUnits / hub.capacityUnits * 100).toStringAsFixed(0)}%', style: AppTypography.mono.copyWith(fontWeight: FontWeight.bold, color: AppColors.success)),
                  ],
                ),
                Slider(
                  value: currentUnits.toDouble(),
                  min: 0,
                  max: hub.capacityUnits.toDouble(),
                  divisions: 50,
                  activeColor: AppColors.success,
                  onChanged: (val) => setDialogState(() => currentUnits = val.toInt()),
                ),
                const SizedBox(height: 12),
                DropdownButtonFormField<String>(
                  initialValue: status,
                  decoration: const InputDecoration(labelText: 'Operational Status'),
                  items: const [
                    DropdownMenuItem(value: 'Active', child: Text('Active (Normal Operations)')),
                    DropdownMenuItem(value: 'OperatingAtCapacity', child: Text('Operating At Capacity (Congested)')),
                    DropdownMenuItem(value: 'Maintenance', child: Text('Maintenance (Docks Restricted)')),
                    DropdownMenuItem(value: 'Standby', child: Text('Standby')),
                  ],
                  onChanged: (val) => setDialogState(() => status = val ?? status),
                ),
              ],
            ),
          ),
          actions: [
            TextButton(onPressed: () => Navigator.pop(ctx), child: const Text('Cancel')),
            ElevatedButton(
              style: ElevatedButton.styleFrom(backgroundColor: AppColors.primary, foregroundColor: Colors.white),
              onPressed: () async {
                Navigator.pop(ctx);
                await widget.apiClient.hubs.updateLogisticsHubMetrics(hub.id, {
                  'currentInventoryUnits': currentUnits,
                  'activeDockDoors': activeDocks,
                  'status': status,
                });
                await _loadHubs();
              },
              child: const Text('Update Operational State'),
            ),
          ],
        ),
      ),
    );
  }

  void _dispatchDrone(LogisticsHubModel hub) async {
    final result = await widget.apiClient.hubs.dispatchDroneFromHub(hub.id);
    if (mounted) {
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          backgroundColor: AppColors.surfaceElevated,
          content: Row(
            children: [
              const Icon(Icons.flight_takeoff, color: Color(0xFF06B6D4), size: 20),
              const SizedBox(width: 10),
              Expanded(
                child: Text(
                  'Autonomous Drone Corridor flight launched from ${hub.code}! Flight ID: ${result?["flightId"] ?? "DRONE-FLIGHT"} (+120m corridor).',
                  style: TextStyle(color: AppColors.textPrimary, fontWeight: FontWeight.bold, fontSize: 12),
                ),
              ),
            ],
          ),
          duration: const Duration(seconds: 4),
        ),
      );
    }
  }

  @override
  Widget build(BuildContext context) {
    return Dialog(
      backgroundColor: AppColors.surface,
      insetPadding: const EdgeInsets.symmetric(horizontal: 24, vertical: 24),
      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(16)),
      child: ConstrainedBox(
        constraints: const BoxConstraints(maxWidth: 1100, maxHeight: 850),
        child: Padding(
          padding: const EdgeInsets.all(24.0),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              // Modal Header
              Row(
                children: [
                  Container(
                    padding: const EdgeInsets.all(10),
                    decoration: BoxDecoration(
                      color: AppColors.primaryGlow,
                      borderRadius: BorderRadius.circular(10),
                    ),
                    child: const Icon(Icons.hub_outlined, color: AppColors.primary, size: 24),
                  ),
                  const SizedBox(width: 14),
                  Expanded(
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Text('Enterprise Logistics Hub Network & Facilities', style: AppTypography.h2),
                        const SizedBox(height: 2),
                        Text(
                          'Distribution Centers (CD), Cross-Docking Terminals, Loading Docks & Enterprise Map Topology',
                          style: AppTypography.bodySmall.copyWith(color: AppColors.textMuted),
                        ),
                      ],
                    ),
                  ),
                  ElevatedButton.icon(
                    style: ElevatedButton.styleFrom(
                      backgroundColor: AppColors.primary,
                      foregroundColor: Colors.white,
                      padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 10),
                    ),
                    icon: const Icon(Icons.add_business, size: 16),
                    label: const Text('Register Facility'),
                    onPressed: _openRegisterDialog,
                  ),
                  const SizedBox(width: 8),
                  IconButton(
                    icon: Icon(Icons.close, color: AppColors.textMuted),
                    onPressed: () => Navigator.pop(context),
                  ),
                ],
              ),

              const SizedBox(height: 20),

              // KPI Metric Cards Ribbon
              Wrap(
                spacing: 12,
                runSpacing: 10,
                children: [
                  _buildKpiCard('TOTAL FACILITIES', '${_hubs.length} Hubs', Icons.warehouse, AppColors.primary),
                  _buildKpiCard('STORED INVENTORY', '${(_totalInventory / 1000).toStringAsFixed(1)}k / ${(_totalCapacity / 1000).toStringAsFixed(0)}k Units', Icons.inventory_2, AppColors.info),
                  _buildKpiCard('ACTIVE LOADING DOCKS', '$_totalActiveDocks / $_totalDocks Active', Icons.dock, AppColors.success),
                  _buildKpiCard('FLEET DEPLOYED', '$_totalFleet Units', Icons.local_shipping, AppColors.warning),
                ],
              ),

              const SizedBox(height: 20),

              // Filter & Search Bar
              Row(
                children: [
                  _buildTypeTab('All', 'All'),
                  const SizedBox(width: 8),
                  _buildTypeTab('Distribution Centers', 'DistributionCenter'),
                  const SizedBox(width: 8),
                  _buildTypeTab('Cross-Docking', 'CrossDocking'),
                  const SizedBox(width: 8),
                  _buildTypeTab('Air Cargo', 'AirCargoHub'),
                  const Spacer(),
                  SizedBox(
                    width: 260,
                    height: 38,
                    child: TextField(
                      style: AppTypography.bodyMedium,
                      onChanged: (val) => setState(() => _searchQuery = val),
                      decoration: InputDecoration(
                        hintText: 'Search hub code, city...',
                        prefixIcon: Icon(Icons.search, size: 18, color: AppColors.textMuted),
                        contentPadding: const EdgeInsets.symmetric(vertical: 0, horizontal: 12),
                      ),
                    ),
                  ),
                ],
              ),

              const SizedBox(height: 16),

              // Hubs Grid / List
              Expanded(
                child: _isLoading
                    ? const Center(child: CircularProgressIndicator(color: AppColors.primary))
                    : _filteredHubs.isEmpty
                        ? Center(
                            child: Text('No logistics hubs found matching filter.', style: AppTypography.bodyMedium),
                          )
                        : ListView.separated(
                            itemCount: _filteredHubs.length,
                            separatorBuilder: (_, _) => const SizedBox(height: 14),
                            itemBuilder: (context, index) {
                              final hub = _filteredHubs[index];
                              return _buildHubCard(hub);
                            },
                          ),
              ),
            ],
          ),
        ),
      ),
    );
  }

  Widget _buildKpiCard(String label, String value, IconData icon, Color color) {
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 10),
      decoration: BoxDecoration(
        color: AppColors.surfaceElevated,
        borderRadius: BorderRadius.circular(10),
        border: Border.all(color: AppColors.border),
      ),
      child: Row(
        mainAxisSize: MainAxisSize.min,
        children: [
          Icon(icon, color: color, size: 20),
          const SizedBox(width: 10),
          Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            mainAxisSize: MainAxisSize.min,
            children: [
              Text(label, style: TextStyle(fontSize: 9, fontWeight: FontWeight.bold, color: AppColors.textMuted, letterSpacing: 0.5)),
              const SizedBox(height: 2),
              Text(value, style: AppTypography.mono.copyWith(fontWeight: FontWeight.bold, fontSize: 13, color: AppColors.textPrimary)),
            ],
          ),
        ],
      ),
    );
  }

  Widget _buildTypeTab(String label, String value) {
    final isSelected = _selectedType == value;
    return InkWell(
      onTap: () => setState(() => _selectedType = value),
      borderRadius: BorderRadius.circular(6),
      child: Container(
        padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
        decoration: BoxDecoration(
          color: isSelected ? AppColors.primaryGlow : AppColors.surfaceElevated,
          borderRadius: BorderRadius.circular(6),
          border: Border.all(color: isSelected ? AppColors.primary : AppColors.border),
        ),
        child: Text(
          label,
          style: AppTypography.caption.copyWith(
            fontWeight: isSelected ? FontWeight.bold : FontWeight.w500,
            color: isSelected ? AppColors.primaryHover : AppColors.textSecondary,
          ),
        ),
      ),
    );
  }

  Widget _buildHubCard(LogisticsHubModel hub) {
    final utilColor = hub.utilizationPercentage > 85
        ? AppColors.error
        : (hub.utilizationPercentage > 65 ? AppColors.warning : AppColors.success);

    return Container(
      padding: const EdgeInsets.all(16),
      decoration: BoxDecoration(
        color: AppColors.surfaceElevated,
        borderRadius: BorderRadius.circular(12),
        border: Border.all(color: AppColors.border),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          // Header Row
          Row(
            children: [
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
                decoration: BoxDecoration(
                  color: AppColors.primaryGlow,
                  borderRadius: BorderRadius.circular(6),
                  border: Border.all(color: AppColors.primary.withValues(alpha: 0.3)),
                ),
                child: Text(
                  hub.code,
                  style: AppTypography.mono.copyWith(fontWeight: FontWeight.bold, fontSize: 13, color: AppColors.primaryHover),
                ),
              ),
              const SizedBox(width: 10),
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(hub.name, style: AppTypography.bodyMedium.copyWith(fontWeight: FontWeight.bold)),
                    Text(hub.fullAddress, style: AppTypography.caption.copyWith(color: AppColors.textMuted)),
                  ],
                ),
              ),
              StatusBadge(status: hub.type),
              const SizedBox(width: 8),
              StatusBadge(status: hub.status),
            ],
          ),

          const SizedBox(height: 14),

          // Capacity Utilization Progress Bar
          Row(
            mainAxisAlignment: MainAxisAlignment.spaceBetween,
            children: [
              Text('Warehouse Storage Capacity', style: AppTypography.caption.copyWith(color: AppColors.textSecondary, fontWeight: FontWeight.w600)),
              Text(
                '${hub.currentInventoryUnits.toString()} / ${hub.capacityUnits.toString()} Units (${hub.utilizationPercentage.toStringAsFixed(1)}%)',
                style: AppTypography.mono.copyWith(fontSize: 11, fontWeight: FontWeight.bold, color: utilColor),
              ),
            ],
          ),
          const SizedBox(height: 6),
          ClipRRect(
            borderRadius: BorderRadius.circular(4),
            child: LinearProgressIndicator(
              value: (hub.capacityUnits > 0 ? hub.currentInventoryUnits / hub.capacityUnits : 0.0).clamp(0.0, 1.0),
              backgroundColor: AppColors.voidBackground,
              valueColor: AlwaysStoppedAnimation<Color>(utilColor),
              minHeight: 8,
            ),
          ),

          const SizedBox(height: 14),

          // Operational Metrics Grid
          Wrap(
            spacing: 16,
            runSpacing: 10,
            children: [
              _buildMetricPill(Icons.dock, 'DOCK DOORS', '${hub.activeDockDoors}/${hub.totalDockDoors} Active', AppColors.primaryHover),
              _buildMetricPill(Icons.speed, 'THROUGHPUT', '${hub.throughputPerHour} pkgs/h', AppColors.info),
              _buildMetricPill(Icons.local_shipping, 'ASSIGNED FLEET', '${hub.assignedFleetCount} Vehicles', AppColors.warning),
              _buildMetricPill(Icons.radar, 'COVERAGE ZONE', '${hub.coverageRadiusKm.toStringAsFixed(0)} km Radius', AppColors.success),
            ],
          ),

          const SizedBox(height: 14),

          // Action Buttons Row
          Row(
            mainAxisAlignment: MainAxisAlignment.end,
            children: [
              OutlinedButton.icon(
                icon: const Icon(Icons.flight_takeoff, size: 14),
                label: const Text('Dispatch Drone Corridor'),
                style: OutlinedButton.styleFrom(
                  foregroundColor: const Color(0xFF06B6D4),
                  side: const BorderSide(color: Color(0xFF06B6D4)),
                  padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 8),
                ),
                onPressed: () => _dispatchDrone(hub),
              ),
              const SizedBox(width: 8),
              OutlinedButton.icon(
                icon: const Icon(Icons.tune, size: 14),
                label: const Text('Edit Metrics & Docks'),
                style: OutlinedButton.styleFrom(
                  foregroundColor: AppColors.textSecondary,
                  side: BorderSide(color: AppColors.border),
                  padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 8),
                ),
                onPressed: () => _openEditMetricsDialog(hub),
              ),
              const SizedBox(width: 8),
              ElevatedButton.icon(
                icon: const Icon(Icons.explore, size: 14),
                label: const Text('Locate on Enterprise Map'),
                style: ElevatedButton.styleFrom(
                  backgroundColor: AppColors.primary,
                  foregroundColor: Colors.white,
                  padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 8),
                ),
                onPressed: () {
                  Navigator.pop(context);
                  widget.onHubSelected?.call(hub);
                },
              ),
            ],
          ),
        ],
      ),
    );
  }

  Widget _buildMetricPill(IconData icon, String label, String value, Color color) {
    return Row(
      mainAxisSize: MainAxisSize.min,
      children: [
        Icon(icon, size: 14, color: color),
        const SizedBox(width: 6),
        Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          mainAxisSize: MainAxisSize.min,
          children: [
            Text(label, style: TextStyle(fontSize: 8, fontWeight: FontWeight.bold, color: AppColors.textMuted)),
            Text(value, style: AppTypography.mono.copyWith(fontSize: 11, fontWeight: FontWeight.bold, color: AppColors.textPrimary)),
          ],
        ),
      ],
    );
  }
}
