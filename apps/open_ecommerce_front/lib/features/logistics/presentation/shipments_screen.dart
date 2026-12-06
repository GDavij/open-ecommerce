import 'package:open_ecommerce_front/domains/administration/data/services/database_api.dart';
import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import 'dart:async';
import '../../../core/models/shipment_model.dart';
import 'package:open_ecommerce_front/domains/shipping/data/push/browser_push.dart';
import 'package:open_ecommerce_front/domains/shipping/data/realtime/tracking_hub_client.dart';
import 'package:open_ecommerce_front/domains/shipping/data/shipping_api.dart';
import '../../../core/theme/app_colors.dart';
import '../../../core/theme/app_typography.dart';
import '../../../core/theme/app_theme.dart';
import '../../../shared/components/live_radar_map.dart';
import '../../../shared/components/pin_verification_dialog.dart';
import '../../../shared/components/status_badge.dart';
import '../../../shared/components/fiscal_intake_dialog.dart';
import '../../../shared/components/delivery_failure_dialog.dart';
import '../../../shared/components/manifests_dialog.dart';
import '../../../shared/components/real_interactive_map.dart';
import '../../../shared/components/digital_twin_3d_map.dart';
import '../../../shared/components/logistics_hubs_dialog.dart';
import '../../../core/auth/permission_service.dart';

enum MapViewMode { digitalTwin3d, realMap, sonarRadar }

class ShipmentsScreen extends StatefulWidget {
  const ShipmentsScreen({super.key});

  @override
  State<ShipmentsScreen> createState() => _ShipmentsScreenState();
}

class _ShipmentsScreenState extends State<ShipmentsScreen> {
  final ShippingApi _api = ShippingApi();
  List<ShipmentModel> _allShipments = [];
  bool _isLoading = true;
  String _filter = 'All';
  String _searchQuery = '';
  ShipmentModel? _selectedShipment;
  ShipmentTrackingConnection? _tracking;
  MapViewMode _mapViewMode = MapViewMode.digitalTwin3d;
  bool _isMapFullscreen = false;
  bool _isFullscreenDockCollapsed = false;
  bool _showSupportClientPin = false;

  @override
  void initState() {
    super.initState();
    _fetchShipments();
    UserSessionController.instance.addListener(_onUserSessionChanged);
    ThemeController.mode.addListener(_onThemeChanged);
  }

  @override
  void dispose() {
    UserSessionController.instance.removeListener(_onUserSessionChanged);
    ThemeController.mode.removeListener(_onThemeChanged);
    _tracking?.close();
    super.dispose();
  }

  void _onThemeChanged() {
    if (mounted) setState(() {});
  }

  void _onUserSessionChanged() {
    if (mounted) setState(() {});
  }

  Future<void> _fetchShipments() async {
    setState(() => _isLoading = true);
    final data = await _api.shipments.getShipments();
    if (mounted) {
      setState(() {
        _allShipments = data;
        _isLoading = false;
        if (_allShipments.isNotEmpty) {
          _selectedShipment = _allShipments.first;
        }
      });
      _watchShipment(_selectedShipment);
    }
  }

  Future<void> _enableStatusAlerts(String trackingNumber) async {
    final message = await registerBrowserPush(api: _api.subscriptions, trackingNumber: trackingNumber);
    if (!mounted) return;
    ScaffoldMessenger.of(context).showSnackBar(
      SnackBar(content: Text(message ?? 'Status alerts are on for $trackingNumber.')),
    );
  }

  void _selectShipment(ShipmentModel shipment) {
    setState(() => _selectedShipment = shipment);
    _watchShipment(shipment);
  }

  Future<void> _watchShipment(ShipmentModel? shipment) async {
    await _tracking?.close();
    _tracking = null;
    if (shipment == null || shipment.trackingNumber.isEmpty) return;
    final connection = SignalRTrackingConnection(
      baseUrl: _api.baseUrl,
      token: _api.transport.bearerToken,
    );
    _tracking = connection;
    try {
      await connection.join(shipment.trackingNumber, (update) {
        if (!mounted) return;
        setState(() {
          final index = _allShipments.indexWhere(
            (item) => item.trackingNumber.toUpperCase() == update.trackingNumber.toUpperCase(),
          );
          if (index == -1) return;
          final current = _allShipments[index];
          final next = ShipmentModel(
            id: current.id,
            orderId: current.orderId,
            trackingNumber: current.trackingNumber,
            deliveryVerificationCode: current.deliveryVerificationCode,
            status: current.status,
            carrierName: current.carrierName,
            courierId: current.courierId,
            fiscalAccessKey: current.fiscalAccessKey,
            fiscalIntakeStatus: current.fiscalIntakeStatus,
            deliveryAttemptsCount: current.deliveryAttemptsCount,
            lastDeliveryFailureReason: current.lastDeliveryFailureReason,
            lastDeliveryFailureNotes: current.lastDeliveryFailureNotes,
            deliveryProofPhotoUrl: current.deliveryProofPhotoUrl,
            destinationAddress: current.destinationAddress,
            estimatedDeliveryTime: current.estimatedDeliveryTime,
            deliveredAt: current.deliveredAt,
            createdAt: current.createdAt,
            routeHistory: [
              ...current.routeHistory,
              WaypointModel(
                id: 'hub-${update.latitude}-${update.longitude}',
                latitude: update.latitude,
                longitude: update.longitude,
                speed: update.speed,
                heading: update.heading,
                recordedAt: DateTime.now(),
              ),
            ],
          );
          _allShipments[index] = next;
          if (_selectedShipment?.id == current.id) {
            _selectedShipment = next;
          }
        });
      });
    } catch (_) {}
  }

  List<ShipmentModel> get _filteredShipments {
    return _allShipments.where((s) {
      final matchesFilter = switch (_filter) {
        'InTransit' => s.status == 'InTransit',
        'OutForDelivery' => s.status == 'OutForDelivery',
        'Delivered' => s.status == 'Delivered',
        _ => true,
      };

      final matchesSearch = _searchQuery.isEmpty ||
          s.trackingNumber.toLowerCase().contains(_searchQuery.toLowerCase()) ||
          s.carrierName.toLowerCase().contains(_searchQuery.toLowerCase()) ||
          s.id.toLowerCase().contains(_searchQuery.toLowerCase());

      return matchesFilter && matchesSearch;
    }).toList();
  }

  void _updateShipmentInState(
    ShipmentModel shipment, {
    String? status,
    String? fiscalAccessKey,
    String? fiscalIntakeStatus,
    int? deliveryAttemptsCount,
    String? lastDeliveryFailureReason,
    String? lastDeliveryFailureNotes,
  }) {
    setState(() {
      final idx = _allShipments.indexWhere((s) => s.id == shipment.id);
      if (idx == -1) return;
      final updated = ShipmentModel(
        id: shipment.id,
        orderId: shipment.orderId,
        trackingNumber: shipment.trackingNumber,
        deliveryVerificationCode: shipment.deliveryVerificationCode,
        status: status ?? shipment.status,
        carrierName: shipment.carrierName,
        courierId: shipment.courierId,
        fiscalAccessKey: fiscalAccessKey ?? shipment.fiscalAccessKey,
        fiscalIntakeStatus: fiscalIntakeStatus ?? shipment.fiscalIntakeStatus,
        deliveryAttemptsCount: deliveryAttemptsCount ?? shipment.deliveryAttemptsCount,
        lastDeliveryFailureReason: lastDeliveryFailureReason ?? shipment.lastDeliveryFailureReason,
        lastDeliveryFailureNotes: lastDeliveryFailureNotes ?? shipment.lastDeliveryFailureNotes,
        deliveryProofPhotoUrl: shipment.deliveryProofPhotoUrl,
        estimatedDeliveryTime: shipment.estimatedDeliveryTime,
        deliveredAt: shipment.deliveredAt,
        createdAt: shipment.createdAt,
        routeHistory: shipment.routeHistory,
      );
      _allShipments[idx] = updated;
      if (_selectedShipment?.id == shipment.id) {
        _selectedShipment = updated;
      }
    });
  }

  void _openPinVerification(ShipmentModel shipment) {
    final user = UserSessionController.instance.currentUser;
    if (!user.hasPermission(AppPermission.shippingVerifyDelivery)) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(
          backgroundColor: AppColors.error,
          content: Text('Access Denied: Only authorized Shippers, Couriers, and Fleet Managers can verify delivery PIN handover.'),
        ),
      );
      return;
    }

    showDialog(
      context: context,
      barrierColor: Colors.black.withValues(alpha: 0.75),
      builder: (ctx) => PinVerificationDialog(
        shipment: shipment,
        onDelivered: () => _updateShipmentInState(shipment, status: 'Delivered'),
      ),
    );
  }

  void _openFiscalIntake(ShipmentModel shipment) {
    FiscalIntakeDialog.show(
      context,
      shipment,
      _api,
      onIntakeCompleted: (result) => _updateShipmentInState(
        shipment,
        fiscalAccessKey: result.fiscalAccessKey,
        fiscalIntakeStatus: result.fiscalIntakeStatus,
      ),
    );
  }

  void _openDeliveryFailure(ShipmentModel shipment) {
    DeliveryFailureDialog.show(
      context,
      shipment,
      _api,
      onFailureRecorded: () {
        final nextAttempts = shipment.deliveryAttemptsCount + 1;
        _updateShipmentInState(
          shipment,
          status: nextAttempts >= 3 ? 'ReturnedToSender' : null,
          deliveryAttemptsCount: nextAttempts,
          lastDeliveryFailureReason: 'DeliveryAttemptFailed',
          lastDeliveryFailureNotes: 'Recorded via logistics control tower.',
        );
      },
    );
  }

  @override
  Widget build(BuildContext context) {
    if (_isMapFullscreen) {
      return _buildFullscreenMapCockpit(context);
    }

    final isDesktop = MediaQuery.of(context).size.width >= 1000;

    return Padding(
      padding: const EdgeInsets.all(28.0),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          // Header Row
          Row(
            mainAxisAlignment: MainAxisAlignment.spaceBetween,
            children: [
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text('Logistics & Telemetry Fleet', style: AppTypography.h1),
                    const SizedBox(height: 4),
                    Text(
                      'Real-time GPS waypoints, high-frequency telemetry ingestion, and client PIN verification.',
                      style: AppTypography.bodyMedium,
                    ),
                  ],
                ),
              ),
              const SizedBox(width: 16),
              Flexible(
                child: Align(
                  alignment: Alignment.centerRight,
                  child: Wrap(
                    alignment: WrapAlignment.end,
                    spacing: 8,
                    runSpacing: 8,
                    crossAxisAlignment: WrapCrossAlignment.center,
                    children: [
                  ElevatedButton.icon(
                    style: ElevatedButton.styleFrom(
                      backgroundColor: AppColors.primaryGlow,
                      foregroundColor: AppColors.primaryHover,
                      elevation: 0,
                      side: BorderSide(color: AppColors.primary.withValues(alpha: 0.3)),
                      padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 12),
                    ),
                    icon: const Icon(Icons.fullscreen, size: 18),
                    label: const Text('3D Full Screen Map'),
                    onPressed: () => setState(() => _isMapFullscreen = true),
                  ),
                  ElevatedButton.icon(
                    style: ElevatedButton.styleFrom(
                      backgroundColor: AppColors.surfaceElevated,
                      foregroundColor: AppColors.textPrimary,
                      elevation: 0,
                      side: BorderSide(color: AppColors.border),
                      padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 12),
                    ),
                    icon: const Icon(Icons.hub_outlined, size: 16, color: Color(0xFF6366F1)),
                    label: const Text('Enterprise Hubs'),
                    onPressed: () => LogisticsHubsDialog.show(context, _api),
                  ),
                  ElevatedButton.icon(
                    style: ElevatedButton.styleFrom(
                      backgroundColor: AppColors.primary,
                      foregroundColor: Colors.white,
                      padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 12),
                    ),
                    icon: const Icon(Icons.alt_route, size: 16),
                    label: const Text('Romaneios & Manifests'),
                    onPressed: () => ManifestsDialog.show(context, _api, _allShipments),
                  ),
                  IconButton(
                    icon: Icon(Icons.refresh, color: AppColors.textSecondary),
                    tooltip: 'Refresh Shipments',
                    onPressed: _fetchShipments,
                  ),
                  Container(
                    padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 6),
                    decoration: BoxDecoration(
                      color: AppColors.surfaceElevated,
                      borderRadius: BorderRadius.circular(8),
                      border: Border.all(color: AppColors.border),
                    ),
                    child: Row(
                      mainAxisSize: MainAxisSize.min,
                      children: [
                        Icon(Icons.sensors, color: AppColors.success, size: 14),
                        const SizedBox(width: 6),
                        Flexible(
                          child: Text(
                            'MQTT & SSE Active',
                            overflow: TextOverflow.ellipsis,
                            style: AppTypography.caption.copyWith(color: AppColors.success, fontWeight: FontWeight.bold),
                          ),
                        ),
                      ],
                    ),
                  ),
                ],
                  ),
                ),
              ),
            ],
          ),

          const SizedBox(height: 24),

          // Filters and Search Bar
          Wrap(
            spacing: 8,
            runSpacing: 8,
            crossAxisAlignment: WrapCrossAlignment.center,
            children: [
              _buildFilterChip('All', 'All'),
              _buildFilterChip('In Transit', 'InTransit'),
              _buildFilterChip('Out for Delivery', 'OutForDelivery'),
              _buildFilterChip('Delivered', 'Delivered'),
              SizedBox(
                width: 260,
                height: 38,
                child: TextField(
                  style: AppTypography.bodyMedium,
                  onChanged: (val) => setState(() => _searchQuery = val),
                  decoration: InputDecoration(
                    hintText: 'Search tracking #, carrier...',
                    prefixIcon: Icon(Icons.search, size: 18, color: AppColors.textMuted),
                    contentPadding: const EdgeInsets.symmetric(vertical: 0, horizontal: 12),
                  ),
                ),
              ),
            ],
          ),

          const SizedBox(height: 20),

          // Main Content
          Expanded(
            child: _isLoading
                ? const Center(child: CircularProgressIndicator(color: AppColors.primary))
                : _filteredShipments.isEmpty
                    ? _buildEmptyState()
                    : isDesktop
                        ? Row(
                            crossAxisAlignment: CrossAxisAlignment.start,
                            children: [
                              // Left: Shipments List
                              Expanded(
                                flex: 5,
                                child: _buildShipmentsTable(),
                              ),
                              const SizedBox(width: 20),
                              // Right: Selected Shipment Detail & Radar Map
                              Expanded(
                                flex: 4,
                                child: _buildDetailPanel(),
                              ),
                            ],
                          )
                        : SingleChildScrollView(
                            child: Column(
                              children: [
                                _buildShipmentsTable(isMobile: true),
                                const SizedBox(height: 20),
                                if (_selectedShipment != null) _buildDetailPanel(),
                              ],
                            ),
                          ),
          ),
        ],
      ),
    );
  }

  Widget _buildFilterChip(String label, String value) {
    final isSelected = _filter == value;
    return InkWell(
      onTap: () => setState(() => _filter = value),
      borderRadius: BorderRadius.circular(6),
      child: Container(
        padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 8),
        decoration: BoxDecoration(
          color: isSelected ? AppColors.primaryGlow : AppColors.surface,
          borderRadius: BorderRadius.circular(6),
          border: Border.all(
            color: isSelected ? AppColors.primary : AppColors.border,
            width: 1,
          ),
        ),
        child: Text(
          label,
          style: AppTypography.caption.copyWith(
            color: isSelected ? AppColors.primaryHover : AppColors.textSecondary,
            fontWeight: isSelected ? FontWeight.w600 : FontWeight.w500,
          ),
        ),
      ),
    );
  }

  Widget _buildShipmentsTable({bool isMobile = false}) {
    return Container(
      decoration: BoxDecoration(
        color: AppColors.surface,
        borderRadius: BorderRadius.circular(12),
        border: Border.all(color: AppColors.border),
      ),
      child: ListView.separated(
        shrinkWrap: isMobile,
        physics: isMobile ? const NeverScrollableScrollPhysics() : null,
        itemCount: _filteredShipments.length,
        separatorBuilder: (_, _) => Divider(color: AppColors.border, height: 1),
        itemBuilder: (context, index) {
          final shipment = _filteredShipments[index];
          final isSelected = _selectedShipment?.id == shipment.id;

          return InkWell(
            onTap: () => _selectShipment(shipment),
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
                    child: Icon(Icons.local_shipping_outlined, color: AppColors.textSecondary, size: 20),
                  ),
                  const SizedBox(width: 16),
                  Expanded(
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Wrap(
                          crossAxisAlignment: WrapCrossAlignment.center,
                          spacing: 8,
                          runSpacing: 4,
                          children: [
                            Text(
                              shipment.trackingNumber,
                              style: AppTypography.mono.copyWith(fontWeight: FontWeight.bold, fontSize: 14),
                            ),
                            StatusBadge(status: shipment.status),
                            StatusBadge(status: shipment.fiscalIntakeStatus),
                            if (shipment.deliveryAttemptsCount > 0) ...[
                              Container(
                                padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 2),
                                decoration: BoxDecoration(
                                  color: AppColors.warning.withValues(alpha: 0.15),
                                  borderRadius: BorderRadius.circular(4),
                                  border: Border.all(color: AppColors.warning.withValues(alpha: 0.4)),
                                ),
                                child: Text(
                                  '${shipment.deliveryAttemptsCount}/3 attempts',
                                  style: AppTypography.caption.copyWith(
                                    color: AppColors.warning,
                                    fontSize: 10,
                                    fontWeight: FontWeight.bold,
                                  ),
                                ),
                              ),
                            ],
                          ],
                        ),
                        const SizedBox(height: 4),
                        Text(
                          '${shipment.carrierName} • Courier: ${shipment.courierId ?? "Pending"} • ${shipment.routeHistory.length} GPS pings',
                          style: AppTypography.caption.copyWith(color: AppColors.textMuted),
                        ),
                      ],
                    ),
                  ),
                  Column(
                    crossAxisAlignment: CrossAxisAlignment.end,
                    children: [
                      Text(
                        'ETA: ${shipment.estimatedDeliveryTime == null ? 'Not scheduled' : DateFormat('HH:mm').format(shipment.estimatedDeliveryTime!.toLocal())}',
                        style: AppTypography.caption.copyWith(color: AppColors.textPrimary, fontWeight: FontWeight.w600),
                      ),
                      const SizedBox(height: 2),
                      Text(
                        DateFormat('dd/MM/yyyy').format(shipment.createdAt.toLocal()),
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

  Widget _buildMapTabButton(String label, IconData icon, MapViewMode mode, {bool isFirst = false, bool isLast = false}) {
    final isSelected = _mapViewMode == mode;
    final borderRadius = BorderRadius.horizontal(
      left: isFirst ? const Radius.circular(7) : Radius.zero,
      right: isLast ? const Radius.circular(7) : Radius.zero,
    );

    return InkWell(
      onTap: () => setState(() => _mapViewMode = mode),
      borderRadius: borderRadius,
      child: Container(
        padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 6),
        decoration: BoxDecoration(
          color: isSelected ? AppColors.primary : Colors.transparent,
          borderRadius: borderRadius,
        ),
        child: Row(
          mainAxisSize: MainAxisSize.min,
          children: [
            Icon(icon, size: 14, color: isSelected ? Colors.white : AppColors.textSecondary),
            const SizedBox(width: 5),
            Text(
              label,
              style: AppTypography.caption.copyWith(
                color: isSelected ? Colors.white : AppColors.textSecondary,
                fontWeight: FontWeight.bold,
                fontSize: 11,
              ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _buildDetailPanel() {
    if (_selectedShipment == null) return const SizedBox.shrink();
    final shipment = _selectedShipment!;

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
          // Selected Header
          Row(
            mainAxisAlignment: MainAxisAlignment.spaceBetween,
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text('Telemetry & Spatial Routing', style: AppTypography.h3),
                    const SizedBox(height: 2),
                    Text('Tracking: ${shipment.trackingNumber}', style: AppTypography.mono.copyWith(color: AppColors.textMuted, fontSize: 12)),
                  ],
                ),
              ),
              const SizedBox(width: 8),
              StatusBadge(status: shipment.status),
            ],
          ),
          const SizedBox(height: 10),
          Wrap(
            spacing: 8,
            runSpacing: 8,
            crossAxisAlignment: WrapCrossAlignment.center,
            children: [
              OutlinedButton.icon(
                onPressed: () => _enableStatusAlerts(shipment.trackingNumber),
                icon: const Icon(Icons.notifications_outlined, size: 16),
                label: const Text('Enable status alerts'),
              ),
              // Map Mode Switcher
              Container(
                decoration: BoxDecoration(
                  color: AppColors.surfaceElevated,
                  borderRadius: BorderRadius.circular(8),
                  border: Border.all(color: AppColors.border),
                ),
                child: Row(
                  mainAxisSize: MainAxisSize.min,
                  children: [
                    _buildMapTabButton('3D Twin', Icons.view_in_ar, MapViewMode.digitalTwin3d, isFirst: true),
                    _buildMapTabButton('Real Map', Icons.map_outlined, MapViewMode.realMap),
                    _buildMapTabButton('Radar', Icons.radar, MapViewMode.sonarRadar, isLast: true),
                  ],
                ),
              ),
              OutlinedButton.icon(
                icon: const Icon(Icons.fullscreen, size: 18),
                label: const Text('3D View'),
                onPressed: () => setState(() => _isMapFullscreen = true),
              ),
            ],
          ),

          const SizedBox(height: 16),

          // Map View (3D Digital Twin, Real Street Map, or Sonar Radar)
          ClipRRect(
            borderRadius: BorderRadius.circular(8),
            child: SizedBox(
              height: _mapViewMode == MapViewMode.digitalTwin3d
                  ? (MediaQuery.of(context).size.width < 1000
                      ? (MediaQuery.of(context).orientation == Orientation.landscape ? 260 : 360)
                      : 440)
                  : (_mapViewMode == MapViewMode.realMap ? 360 : 240),
              width: double.infinity,
              child: switch (_mapViewMode) {
                MapViewMode.digitalTwin3d => DigitalTwin3dMap(
                    key: ValueKey('digital_twin_3d_${AppColors.isDark}'),
                    selectedShipment: shipment,
                    allShipments: _allShipments,
                    selectedTrackingNumber: shipment.trackingNumber,
                    onShipmentSelected: _selectShipment,
                    onHandoverRequested: () => _openPinVerification(shipment),
                    onSeedRequested: () async {
                      setState(() => _isLoading = true);
                      await DatabaseApi(transport: _api.transport).seedEnterpriseData();
                      await _fetchShipments();
                    },
                  ),
                MapViewMode.realMap => RealInteractiveMap(
                    key: ValueKey('real_map_${shipment.id}_${AppColors.isDark}'),
                    selectedShipment: shipment,
                    allShipments: _allShipments,
                  ),
                MapViewMode.sonarRadar => LiveRadarMap(key: ValueKey('radar_map_${shipment.id}_${AppColors.isDark}'), shipment: shipment),
              },
            ),
          ),

          const SizedBox(height: 20),

          // Fiscal Gate Card
          Container(
            padding: const EdgeInsets.all(14),
            decoration: BoxDecoration(
              color: AppColors.surfaceElevated,
              borderRadius: BorderRadius.circular(10),
              border: Border.all(
                color: shipment.fiscalIntakeStatus == 'Verified'
                    ? AppColors.success.withValues(alpha: 0.3)
                    : (shipment.fiscalIntakeStatus == 'FiscalHold' ? AppColors.error.withValues(alpha: 0.3) : AppColors.border),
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
                        Icon(
                          shipment.fiscalIntakeStatus == 'Verified'
                              ? Icons.verified
                              : (shipment.fiscalIntakeStatus == 'FiscalHold' ? Icons.gpp_bad : Icons.document_scanner),
                          size: 18,
                          color: shipment.fiscalIntakeStatus == 'Verified'
                              ? AppColors.success
                              : (shipment.fiscalIntakeStatus == 'FiscalHold' ? AppColors.error : AppColors.primary),
                        ),
                        const SizedBox(width: 8),
                        Text('Fiscal Custody Intake (OCR)', style: AppTypography.bodySmall.copyWith(fontWeight: FontWeight.w600)),
                      ],
                    ),
                    StatusBadge(status: shipment.fiscalIntakeStatus),
                  ],
                ),
                const SizedBox(height: 6),
                if (shipment.fiscalAccessKey != null) ...[
                  Text(
                    'NF-e Key: ${shipment.fiscalAccessKey}',
                    style: TextStyle(fontFamily: 'monospace', fontSize: 11, color: AppColors.textSecondary),
                  ),
                  const SizedBox(height: 6),
                ],
                SizedBox(
                  width: double.infinity,
                  child: OutlinedButton.icon(
                    onPressed: () => _openFiscalIntake(shipment),
                    icon: const Icon(Icons.document_scanner_outlined, size: 16),
                    label: Text(shipment.fiscalIntakeStatus == 'Verified' ? 'Re-inspect DANFE Document' : 'Verify Fiscal Intake (OCR)'),
                    style: OutlinedButton.styleFrom(
                      foregroundColor: AppColors.primary,
                      side: BorderSide(color: AppColors.primary),
                    ),
                  ),
                ),
              ],
            ),
          ),

          const SizedBox(height: 12),

          // Security Handover Section (Physical Shipper ↔ Client Handover)
          Container(
            padding: const EdgeInsets.all(16),
            decoration: BoxDecoration(
              color: AppColors.surfaceElevated,
              borderRadius: BorderRadius.circular(10),
              border: Border.all(
                color: shipment.status == 'Delivered' ? AppColors.success.withValues(alpha: 0.3) : AppColors.primary.withValues(alpha: 0.3),
              ),
            ),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Wrap(
                  alignment: WrapAlignment.spaceBetween,
                  crossAxisAlignment: WrapCrossAlignment.center,
                  spacing: 8,
                  runSpacing: 6,
                  children: [
                    Row(
                      mainAxisSize: MainAxisSize.min,
                      children: [
                        Icon(
                          shipment.status == 'Delivered' ? Icons.verified_user_outlined : Icons.handshake_outlined,
                          size: 18,
                          color: shipment.status == 'Delivered' ? AppColors.success : AppColors.primary,
                        ),
                        const SizedBox(width: 8),
                        Text(
                          'Physical Custody & Doorstep Handover',
                          style: AppTypography.bodySmall.copyWith(fontWeight: FontWeight.w600, color: AppColors.textPrimary),
                        ),
                      ],
                    ),
                    Container(
                      padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
                      decoration: BoxDecoration(
                        color: shipment.status == 'Delivered'
                            ? AppColors.success.withValues(alpha: 0.15)
                            : AppColors.warning.withValues(alpha: 0.15),
                        borderRadius: BorderRadius.circular(6),
                      ),
                      child: Text(
                        shipment.status == 'Delivered'
                            ? 'HANDOVER COMPLETE'
                            : 'AWAITING CLIENT PIN AT DOORSTEP',
                        style: AppTypography.caption.copyWith(
                          color: shipment.status == 'Delivered' ? AppColors.success : AppColors.warning,
                          fontWeight: FontWeight.bold,
                          fontSize: 10,
                        ),
                      ),
                    ),
                  ],
                ),
                const SizedBox(height: 8),
                Text(
                  'Physical verification occurs in-person: the Client provides their 6-digit confirmation PIN to the Shipper (Courier) at the delivery doorstep. Headquarters monitors legal custody state.',
                  style: AppTypography.caption.copyWith(color: AppColors.textMuted),
                ),
                const SizedBox(height: 12),
                Wrap(
                  alignment: WrapAlignment.spaceBetween,
                  crossAxisAlignment: WrapCrossAlignment.center,
                  spacing: 12,
                  runSpacing: 10,
                  children: [
                    // Client PIN Display (Masked with Support Reveal)
                    Row(
                      mainAxisSize: MainAxisSize.min,
                      children: [
                        Container(
                          padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 8),
                          decoration: BoxDecoration(
                            color: AppColors.voidBackground,
                            borderRadius: BorderRadius.circular(6),
                            border: Border.all(color: AppColors.border),
                          ),
                          child: Text(
                            _showSupportClientPin ? shipment.deliveryVerificationCode : '••••••',
                            style: AppTypography.mono.copyWith(fontSize: 18, fontWeight: FontWeight.bold, letterSpacing: 3.0, color: AppColors.primaryHover),
                          ),
                        ),
                        const SizedBox(width: 8),
                        IconButton(
                          icon: Icon(_showSupportClientPin ? Icons.visibility_off : Icons.visibility, size: 18, color: AppColors.textMuted),
                          tooltip: _showSupportClientPin ? 'Hide PIN' : 'Reveal PIN (Support Line Only)',
                          onPressed: () => setState(() => _showSupportClientPin = !_showSupportClientPin),
                        ),
                      ],
                    ),
                    if (shipment.status != 'Delivered')
                      Wrap(
                        spacing: 8,
                        runSpacing: 8,
                        children: [
                          if (UserSessionController.instance.canSwitchDemoProfiles)
                          OutlinedButton.icon(
                            icon: const Icon(Icons.badge_outlined, size: 16),
                            label: const Text('Demo: Open Courier Profile'),
                            style: OutlinedButton.styleFrom(
                              foregroundColor: AppColors.textPrimary,
                              side: BorderSide(color: AppColors.border),
                            ),
                            onPressed: UserSessionController.instance.canSwitchDemoProfiles ? () {
                              UserSessionController.instance.switchUser(UserProfile.courierDriver);
                              ScaffoldMessenger.of(context).showSnackBar(
                                const SnackBar(
                                  content: Text('Opened the local courier demonstration profile.'),
                                  duration: Duration(seconds: 3),
                                ),
                              );
                            } : null,
                          ),
                          OutlinedButton.icon(
                            icon: const Icon(Icons.report_problem_outlined, size: 16),
                            label: const Text('Log Ocorrência'),
                            style: OutlinedButton.styleFrom(
                              foregroundColor: AppColors.warning,
                              side: BorderSide(color: AppColors.warning),
                            ),
                            onPressed: () => _openDeliveryFailure(shipment),
                          ),
                          ElevatedButton.icon(
                            icon: const Icon(Icons.handshake_outlined, size: 16),
                            label: const Text('Simulate Handover Terminal'),
                            style: ElevatedButton.styleFrom(
                              backgroundColor: AppColors.primary,
                              foregroundColor: Colors.white,
                            ),
                            onPressed: () => _openPinVerification(shipment),
                          ),
                        ],
                      )
                    else
                      Container(
                        padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
                        decoration: BoxDecoration(
                          color: AppColors.successGlow,
                          borderRadius: BorderRadius.circular(6),
                        ),
                        child: Row(
                          mainAxisSize: MainAxisSize.min,
                          children: [
                            Icon(Icons.check_circle, size: 14, color: AppColors.success),
                            const SizedBox(width: 6),
                            Text(
                              'Handover Verified & Custody Transferred',
                              style: AppTypography.caption.copyWith(color: AppColors.success, fontWeight: FontWeight.bold),
                            ),
                          ],
                        ),
                      ),
                  ],
                ),
              ],
            ),
          ),

          const SizedBox(height: 16),

          // Waypoints telemetry log
          Text('GPS Waypoints Timeline (${shipment.routeHistory.length})', style: AppTypography.bodySmall.copyWith(fontWeight: FontWeight.w600)),
          const SizedBox(height: 8),
          SizedBox(
            height: 140,
            child: Container(
              decoration: BoxDecoration(
                color: AppColors.voidBackground,
                borderRadius: BorderRadius.circular(8),
                border: Border.all(color: AppColors.border),
              ),
              child: shipment.routeHistory.isEmpty
                  ? Center(child: Text('No GPS telemetry received yet.', style: AppTypography.caption.copyWith(color: AppColors.textMuted)))
                  : ListView.separated(
                      padding: const EdgeInsets.all(10),
                      itemCount: shipment.routeHistory.length,
                      separatorBuilder: (_, _) => Divider(color: AppColors.border, height: 12),
                      itemBuilder: (context, index) {
                        final wp = shipment.routeHistory[index];
                        return Row(
                          children: [
                            Icon(Icons.navigation, size: 14, color: AppColors.primaryHover),
                            const SizedBox(width: 8),
                            Expanded(
                              child: Text(
                                'Lat: ${wp.latitude.toStringAsFixed(4)}, Lon: ${wp.longitude.toStringAsFixed(4)}',
                                style: AppTypography.mono.copyWith(fontSize: 11, color: AppColors.textSecondary),
                              ),
                            ),
                            Text(
                              '${wp.speed?.toStringAsFixed(0) ?? "0"} km/h',
                              style: AppTypography.mono.copyWith(fontSize: 11, color: AppColors.textPrimary, fontWeight: FontWeight.bold),
                            ),
                            const SizedBox(width: 12),
                            Text(
                              DateFormat('HH:mm:ss').format(wp.recordedAt.toLocal()),
                              style: AppTypography.caption.copyWith(fontSize: 10, color: AppColors.textMuted),
                            ),
                          ],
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

  Widget _buildEmptyState() {
    final isDbEmpty = _allShipments.isEmpty;
    return Center(
      child: SingleChildScrollView(
        child: Column(
        mainAxisSize: MainAxisSize.min,
        children: [
          Icon(isDbEmpty ? Icons.cloud_queue : Icons.inbox_outlined, size: 56, color: AppColors.textMuted),
          const SizedBox(height: 16),
          Text(
            isDbEmpty ? 'No Shipments in Enterprise Database' : 'No shipments found matching criteria',
            style: AppTypography.h3,
          ),
          const SizedBox(height: 8),
          Text(
            isDbEmpty
                ? 'The shipment list is empty.'
                : 'Try adjusting the search query or status filter.',
            style: AppTypography.bodyMedium,
            textAlign: TextAlign.center,
          ),
          if (isDbEmpty) ...[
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
                setState(() => _isLoading = true);
                final ok = await DatabaseApi(transport: _api.transport).seedEnterpriseData();
                await _fetchShipments();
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
        ],
        ),
      ),
    );
  }

  Widget _buildFullscreenMapCockpit(BuildContext context) {
    final shipment = _selectedShipment ?? (_allShipments.isNotEmpty ? _allShipments.first : null);
    final isDark = ThemeController.isDark;
    final screenWidth = MediaQuery.of(context).size.width;
    final isMobile = screenWidth < 760;

    return Container(
      color: isDark ? const Color(0xFF030712) : const Color(0xFFF1F5F9),
      child: Column(
        children: [
          // Top Operations Bar (docked cleanly above the map HUD)
          Padding(
            padding: EdgeInsets.fromLTRB(isMobile ? 10 : 16, isMobile ? 10 : 14, isMobile ? 10 : 16, 8),
            child: Container(
              width: double.infinity,
              padding: EdgeInsets.symmetric(horizontal: isMobile ? 10 : 16, vertical: isMobile ? 8 : 10),
              decoration: BoxDecoration(
                color: isDark ? const Color(0xFF0F172A) : Colors.white,
                borderRadius: BorderRadius.circular(12),
                border: Border.all(color: isDark ? const Color(0xFF334155) : const Color(0xFFCBD5E1)),
              ),
              child: Wrap(
                spacing: isMobile ? 8 : 12,
                runSpacing: 8,
                crossAxisAlignment: WrapCrossAlignment.center,
                alignment: WrapAlignment.spaceBetween,
                children: [
                  Row(
                    mainAxisSize: MainAxisSize.min,
                    children: [
                      Container(
                        padding: const EdgeInsets.all(6),
                        decoration: BoxDecoration(
                          color: AppColors.primaryGlow,
                          borderRadius: BorderRadius.circular(8),
                        ),
                        child: const Icon(Icons.view_in_ar, size: 20, color: AppColors.primary),
                      ),
                      const SizedBox(width: 10),
                      Flexible(
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          mainAxisSize: MainAxisSize.min,
                          children: [
                            Text(
                              isMobile ? 'SP 3D TWIN COCKPIT' : 'SP 3D SPATIAL DIGITAL TWIN COCKPIT',
                              style: AppTypography.mono.copyWith(fontWeight: FontWeight.bold, fontSize: isMobile ? 12 : 13, letterSpacing: 0.5),
                            ),
                            Text(
                              isMobile && MediaQuery.of(context).orientation == Orientation.portrait
                                  ? 'Rotate device for wide 3D view'
                                  : 'Full Screen Telemetry • Real-time GPS & Drone Conduits',
                              style: AppTypography.caption.copyWith(color: AppColors.textMuted, fontSize: 11),
                            ),
                          ],
                        ),
                      ),
                    ],
                  ),

                  // Shipment Switcher Dropdown
                  if (_allShipments.isNotEmpty)
                    ConstrainedBox(
                      constraints: BoxConstraints(maxWidth: isMobile ? 220 : 260),
                      child: Container(
                        padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 2),
                        decoration: BoxDecoration(
                          color: isDark ? const Color(0xFF1E293B) : const Color(0xFFF8FAFC),
                          borderRadius: BorderRadius.circular(8),
                          border: Border.all(color: isDark ? const Color(0xFF334155) : const Color(0xFFE2E8F0)),
                        ),
                        child: DropdownButtonHideUnderline(
                          child: DropdownButton<String>(
                            value: shipment?.id,
                            isDense: true,
                            isExpanded: true,
                            dropdownColor: isDark ? const Color(0xFF1E293B) : Colors.white,
                            icon: Icon(Icons.unfold_more, size: 16, color: AppColors.textSecondary),
                            items: _allShipments.map((s) {
                              return DropdownMenuItem(
                                value: s.id,
                                child: Row(
                                  mainAxisSize: MainAxisSize.min,
                                  children: [
                                    Icon(Icons.local_shipping, size: 14, color: AppColors.primaryHover),
                                    const SizedBox(width: 6),
                                    Expanded(
                                      child: Text(
                                        '${s.trackingNumber} (${s.carrierName})',
                                        overflow: TextOverflow.ellipsis,
                                        style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold, fontSize: 12),
                                      ),
                                    ),
                                  ],
                                ),
                              );
                            }).toList(),
                            onChanged: (newId) {
                              if (newId != null) {
                                setState(() {
                                  _selectedShipment = _allShipments.firstWhere((s) => s.id == newId);
                                });
                              }
                            },
                          ),
                        ),
                      ),
                    ),

                  // Map Mode Switcher
                  Container(
                    decoration: BoxDecoration(
                      color: isDark ? const Color(0xFF1E293B) : const Color(0xFFF1F5F9),
                      borderRadius: BorderRadius.circular(8),
                      border: Border.all(color: isDark ? const Color(0xFF334155) : const Color(0xFFCBD5E1)),
                    ),
                    child: Row(
                      mainAxisSize: MainAxisSize.min,
                      children: [
                        _buildMapTabButton('3D Twin', Icons.view_in_ar, MapViewMode.digitalTwin3d, isFirst: true),
                        _buildMapTabButton('Real Map', Icons.map_outlined, MapViewMode.realMap),
                        _buildMapTabButton('Radar', Icons.radar, MapViewMode.sonarRadar, isLast: true),
                      ],
                    ),
                  ),

                  // Quick Light/Dark Toggle
                  IconButton(
                    icon: Icon(isDark ? Icons.light_mode : Icons.dark_mode, size: 18),
                    tooltip: isDark ? 'Switch to Light Theme' : 'Switch to Dark Theme',
                    style: IconButton.styleFrom(
                      backgroundColor: isDark ? const Color(0xFF1E293B) : const Color(0xFFF1F5F9),
                      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(8)),
                    ),
                    onPressed: () => ThemeController.toggleTheme(),
                  ),

                  // Enterprise Hubs Dialog
                  if (!isMobile)
                    OutlinedButton.icon(
                      style: OutlinedButton.styleFrom(
                        foregroundColor: isDark ? Colors.white : const Color(0xFF0F172A),
                        side: BorderSide(color: isDark ? const Color(0xFF334155) : const Color(0xFFCBD5E1)),
                        padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 10),
                        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(8)),
                      ),
                      icon: const Icon(Icons.hub_outlined, size: 16, color: Color(0xFF6366F1)),
                      label: const Text('Enterprise Hubs'),
                      onPressed: () => LogisticsHubsDialog.show(context, _api),
                    ),

                  // Exit Full Screen Button
                  ElevatedButton.icon(
                    style: ElevatedButton.styleFrom(
                      backgroundColor: AppColors.primary,
                      foregroundColor: Colors.white,
                      padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 10),
                      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(8)),
                    ),
                    icon: const Icon(Icons.splitscreen, size: 16),
                    label: const Text('Split View'),
                    onPressed: () => setState(() => _isMapFullscreen = false),
                  ),
                ],
              ),
            ),
          ),

          // Center Map Canvas (unobstructed HUD on desktop & mobile)
          Expanded(
            child: Padding(
              padding: EdgeInsets.symmetric(horizontal: isMobile ? 10 : 16),
              child: ClipRRect(
                borderRadius: BorderRadius.circular(12),
                child: switch (_mapViewMode) {
                  MapViewMode.digitalTwin3d => DigitalTwin3dMap(
                      key: ValueKey('digital_twin_3d_fullscreen_${AppColors.isDark}'),
                      selectedShipment: shipment,
                      allShipments: _allShipments,
                      selectedTrackingNumber: shipment?.trackingNumber,
                      onShipmentSelected: _selectShipment,
                      onHandoverRequested: shipment != null ? () => _openPinVerification(shipment) : null,
                      onSeedRequested: () async {
                        setState(() => _isLoading = true);
                        await DatabaseApi(transport: _api.transport).seedEnterpriseData();
                        await _fetchShipments();
                      },
                    ),
                  MapViewMode.realMap => RealInteractiveMap(
                      key: ValueKey('real_map_fullscreen_${shipment?.id}_${AppColors.isDark}'),
                      selectedShipment: shipment,
                      allShipments: _allShipments,
                    ),
                  MapViewMode.sonarRadar => shipment != null
                      ? LiveRadarMap(key: ValueKey('radar_map_fullscreen_${shipment.id}_${AppColors.isDark}'), shipment: shipment)
                      : const Center(child: Text('Select a shipment for radar telemetry')),
                },
              ),
            ),
          ),

          // Bottom Tactical Action Dock (docked cleanly below the map HUD)
          if (shipment != null)
            Padding(
              padding: EdgeInsets.fromLTRB(isMobile ? 10 : 16, 8, isMobile ? 10 : 16, isMobile ? 10 : 14),
              child: Container(
                padding: EdgeInsets.all(isMobile ? 10 : 14),
                decoration: BoxDecoration(
                  color: isDark ? const Color(0xFF0F172A) : Colors.white,
                  borderRadius: BorderRadius.circular(12),
                  border: Border.all(color: isDark ? const Color(0xFF334155) : const Color(0xFFCBD5E1)),
                ),
                child: Column(
                  mainAxisSize: MainAxisSize.min,
                  children: [
                    // Quick Shipment Summary Line
                    Row(
                      children: [
                        Container(
                          padding: const EdgeInsets.all(8),
                          decoration: BoxDecoration(
                            color: isDark ? const Color(0xFF1E293B) : const Color(0xFFF1F5F9),
                            borderRadius: BorderRadius.circular(8),
                          ),
                          child: Icon(Icons.local_shipping, size: 20, color: AppColors.primaryHover),
                        ),
                        const SizedBox(width: 12),
                        Expanded(
                          child: Column(
                            crossAxisAlignment: CrossAxisAlignment.start,
                            children: [
                              Wrap(
                                spacing: 6,
                                runSpacing: 4,
                                crossAxisAlignment: WrapCrossAlignment.center,
                                children: [
                                  Text(
                                    shipment.trackingNumber,
                                    style: AppTypography.mono.copyWith(fontWeight: FontWeight.bold, fontSize: 14),
                                  ),
                                  StatusBadge(status: shipment.status),
                                  StatusBadge(status: shipment.fiscalIntakeStatus),
                                ],
                              ),
                              const SizedBox(height: 2),
                              Text(
                                'Carrier: ${shipment.carrierName} • Courier: ${shipment.courierId ?? "Pending"} • ETA: ${shipment.estimatedDeliveryTime == null ? "Not scheduled" : DateFormat("HH:mm").format(shipment.estimatedDeliveryTime!.toLocal())}',
                                style: AppTypography.caption.copyWith(color: AppColors.textMuted),
                                maxLines: 1,
                                overflow: TextOverflow.ellipsis,
                              ),
                            ],
                          ),
                        ),

                        // Security Handover Code Pill
                        if (!isMobile) ...[
                          Container(
                            padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 6),
                            decoration: BoxDecoration(
                              color: isDark ? const Color(0xFF020617) : const Color(0xFFF8FAFC),
                              borderRadius: BorderRadius.circular(8),
                              border: Border.all(color: AppColors.primary.withValues(alpha: 0.4)),
                            ),
                            child: Row(
                              mainAxisSize: MainAxisSize.min,
                              children: [
                                Icon(Icons.shield_outlined, size: 14, color: AppColors.primaryHover),
                                const SizedBox(width: 6),
                                Text(
                                  'PIN: ${shipment.deliveryVerificationCode}',
                                  style: AppTypography.mono.copyWith(
                                    fontWeight: FontWeight.bold,
                                    fontSize: 14,
                                    letterSpacing: 2.0,
                                    color: AppColors.primaryHover,
                                  ),
                                ),
                              ],
                            ),
                          ),
                          const SizedBox(width: 12),
                        ],

                        // Dock Collapse/Expand Toggle
                        IconButton(
                          icon: Icon(
                            _isFullscreenDockCollapsed ? Icons.keyboard_arrow_up : Icons.keyboard_arrow_down,
                            size: 20,
                            color: AppColors.textSecondary,
                          ),
                          tooltip: _isFullscreenDockCollapsed ? 'Expand Action Bar' : 'Minimize Action Bar',
                          onPressed: () => setState(() => _isFullscreenDockCollapsed = !_isFullscreenDockCollapsed),
                        ),
                      ],
                    ),

                    if (!_isFullscreenDockCollapsed) ...[
                      const SizedBox(height: 12),
                      const Divider(height: 1),
                      const SizedBox(height: 12),
                      // Operational Action Buttons Wrap
                      Wrap(
                        spacing: 8,
                        runSpacing: 8,
                        children: [
                          ElevatedButton.icon(
                            style: ElevatedButton.styleFrom(
                              backgroundColor: AppColors.primary,
                              foregroundColor: Colors.white,
                              padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 10),
                              shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(8)),
                            ),
                            icon: const Icon(Icons.handshake_outlined, size: 16),
                            label: const Text('Verify PIN Handover'),
                            onPressed: () => _openPinVerification(shipment),
                          ),
                          OutlinedButton.icon(
                            style: OutlinedButton.styleFrom(
                              foregroundColor: AppColors.primary,
                              side: BorderSide(color: AppColors.primary),
                              padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 10),
                              shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(8)),
                            ),
                            icon: const Icon(Icons.document_scanner, size: 16),
                            label: const Text('Fiscal Intake (OCR)'),
                            onPressed: () => _openFiscalIntake(shipment),
                          ),
                          OutlinedButton.icon(
                            style: OutlinedButton.styleFrom(
                              foregroundColor: AppColors.warning,
                              side: BorderSide(color: AppColors.warning),
                              padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 10),
                              shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(8)),
                            ),
                            icon: const Icon(Icons.report_problem_outlined, size: 16),
                            label: const Text('Log Ocorrência'),
                            onPressed: () => _openDeliveryFailure(shipment),
                          ),
                          OutlinedButton.icon(
                            style: OutlinedButton.styleFrom(
                              foregroundColor: AppColors.textSecondary,
                              side: BorderSide(color: AppColors.border),
                              padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 10),
                              shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(8)),
                            ),
                            icon: const Icon(Icons.alt_route, size: 16),
                            label: const Text('Manifests & Romaneios'),
                            onPressed: () => ManifestsDialog.show(context, _api, _allShipments),
                          ),
                        ],
                      ),
                    ],
                  ],
                ),
              ),
            ),
        ],
      ),
    );
  }
}
