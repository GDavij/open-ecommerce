import 'package:open_ecommerce_front/domains/administration/data/services/database_api.dart';
import '../../../core/auth/permission_service.dart';
import 'dart:async';
import 'package:flutter/foundation.dart';
import 'package:flutter/material.dart';
import '../../../core/location/device_position_source.dart';
import '../../../core/models/manifest_model.dart';
import '../../../core/models/shipment_model.dart';
import 'package:open_ecommerce_front/domains/shipping/data/realtime/tracking_hub_client.dart';
import 'package:open_ecommerce_front/domains/shipping/data/shipping_api.dart';
import 'package:open_ecommerce_front/domains/shipping/data/telemetry/courier_location_publisher.dart';
import '../../../core/theme/app_colors.dart';
import '../../../core/theme/app_typography.dart';
import '../../../shared/components/live_radar_map.dart';
import '../../../shared/components/pin_verification_dialog.dart';
import '../../../shared/components/status_badge.dart';

class CourierMobileScreen extends StatefulWidget {
  const CourierMobileScreen({
    super.key,
    this.positions,
    this.tracking,
    this.api,
    this.publisher,
  });

  final DevicePositionSource? positions;
  final ShipmentTrackingConnection? tracking;
  final ShippingApi? api;
  final CourierLocationPublisher? publisher;

  @override
  State<CourierMobileScreen> createState() => _CourierMobileScreenState();
}

class _CourierMobileScreenState extends State<CourierMobileScreen> {
  late final ShippingApi _api = widget.api ?? ShippingApi();
  late final CourierLocationPublisher _publisher = widget.publisher ??
      CourierLocationPublisher(
        api: _api.shipments,
        mobileDriver: !kIsWeb &&
            (defaultTargetPlatform == TargetPlatform.android ||
                defaultTargetPlatform == TargetPlatform.iOS),
      );
  late final DevicePositionSource _positions = widget.positions ?? GeolocatorPositionSource();
  ShipmentModel? _activeShipment;
  List<ShipmentModel> _allAssignedShipments = [];
  DeliveryManifestModel? _activeManifest;
  int _selectedViewTab = 0; // 0 = Cockpit, 1 = Manifest Route
  bool _isLoading = true;
  bool get _browserPreview => kIsWeb && widget.positions == null;
  bool _isTelemetryActive = true;
  StreamSubscription<DeviceFix>? _positionSub;
  ShipmentTrackingConnection? _trackingConnection;
  String? _gpsMessage;
  double _currentSpeed = 0;
  double _currentHeading = 0;
  double _currentLat = 0;
  double _currentLon = 0;
  int _pingsSent = 0;

  @override
  void initState() {
    super.initState();
    _loadCourierAssignment();
  }

  @override
  void dispose() {
    _positionSub?.cancel();
    _trackingConnection?.close();
    super.dispose();
  }

  Future<void> _loadCourierAssignment() async {
    final shipments = await _api.shipments.getShipments();
    final manifests = await _api.manifests.getDeliveryManifests();
    if (mounted) {
      setState(() {
        _allAssignedShipments = shipments;
        _activeShipment = shipments.isEmpty
            ? null
            : shipments.firstWhere(
                (s) => s.status == 'InTransit' || s.status == 'OutForDelivery',
                orElse: () => shipments.first,
              );
        _activeManifest = manifests.where((m) => m.status == 'Dispatched').firstOrNull ?? manifests.firstOrNull;
        _isLoading = false;
      });
      _startDeviceTelemetry();
    }
  }

  void _startDeviceTelemetry() {
    _positionSub?.cancel();
    if (!_isTelemetryActive || _activeShipment == null) return;
    final driverPhone = !kIsWeb &&
        (defaultTargetPlatform == TargetPlatform.android ||
            defaultTargetPlatform == TargetPlatform.iOS);
    if (!driverPhone) {
      _joinTrackingHub();
      if (widget.positions == null) return; // Browser receives tracking; native driver devices collect GPS.
    }
    _positionSub = _positions.watch().listen((fix) async {
      final shipment = _activeShipment;
      if (!mounted || shipment == null || shipment.status == 'Delivered') {
        await _positionSub?.cancel();
        return;
      }
      setState(() {
        _gpsMessage = null;
        _currentLat = fix.latitude;
        _currentLon = fix.longitude;
        _currentSpeed = fix.speed ?? _currentSpeed;
        _currentHeading = fix.heading ?? _currentHeading;
        _pingsSent++;
        final newWaypoint = WaypointModel(
          id: 'ping-$_pingsSent',
          latitude: fix.latitude,
          longitude: fix.longitude,
          speed: fix.speed,
          heading: fix.heading,
          recordedAt: fix.recordedAt,
        );
        _activeShipment = ShipmentModel(
          id: shipment.id,
          orderId: shipment.orderId,
          trackingNumber: shipment.trackingNumber,
          deliveryVerificationCode: shipment.deliveryVerificationCode,
          status: shipment.status,
          carrierName: shipment.carrierName,
          courierId: shipment.courierId,
          fiscalAccessKey: shipment.fiscalAccessKey,
          fiscalIntakeStatus: shipment.fiscalIntakeStatus,
          deliveryAttemptsCount: shipment.deliveryAttemptsCount,
          lastDeliveryFailureReason: shipment.lastDeliveryFailureReason,
          lastDeliveryFailureNotes: shipment.lastDeliveryFailureNotes,
          deliveryProofPhotoUrl: shipment.deliveryProofPhotoUrl,
          destinationAddress: shipment.destinationAddress,
          estimatedDeliveryTime: shipment.estimatedDeliveryTime,
          deliveredAt: shipment.deliveredAt,
          createdAt: shipment.createdAt,
          routeHistory: [...shipment.routeHistory, newWaypoint],
        );
      });
      await _publisher.publish(
        shipmentId: shipment.id,
        courierId: shipment.courierId ?? 'courier',
        fix: fix,
      );
    }, onError: (Object _) {
      if (!mounted) return;
      setState(() => _gpsMessage = 'Location permission is off.');
    });
  }

  Future<void> _joinTrackingHub() async {
    final shipment = _activeShipment;
    if (shipment == null) return;
    final connection = widget.tracking ??
        SignalRTrackingConnection(
          baseUrl: _api.baseUrl,
          token: _api.transport.bearerToken,
        );
    _trackingConnection = connection;
    try {
      await connection.join(shipment.trackingNumber, (update) {
        if (!mounted || update.trackingNumber.toUpperCase() != shipment.trackingNumber.toUpperCase()) {
          return;
        }
        setState(() {
          _currentLat = update.latitude;
          _currentLon = update.longitude;
          _currentSpeed = update.speed ?? _currentSpeed;
          _currentHeading = update.heading ?? _currentHeading;
        });
      });
    } catch (_) {
      if (mounted) {
        setState(() => _gpsMessage = 'Tracking hub is not connected.');
      }
    }
  }

  void _toggleTelemetry() {
    setState(() {
      _isTelemetryActive = !_isTelemetryActive;
      if (_isTelemetryActive) {
        _startDeviceTelemetry();
      } else {
        _positionSub?.cancel();
      }
    });
  }

  void _openHandoverDialog() {
    if (_activeShipment == null) return;
    showDialog(
      context: context,
      barrierColor: Colors.black.withValues(alpha: 0.8),
      builder: (ctx) => PinVerificationDialog(
        shipment: _activeShipment!,
        onDelivered: () {
          _positionSub?.cancel();
          setState(() {
            _isTelemetryActive = false;
            final updated = ShipmentModel(
              id: _activeShipment!.id,
              orderId: _activeShipment!.orderId,
              trackingNumber: _activeShipment!.trackingNumber,
              deliveryVerificationCode: _activeShipment!.deliveryVerificationCode,
              status: 'Delivered',
              carrierName: _activeShipment!.carrierName,
              courierId: _activeShipment!.courierId,
              fiscalAccessKey: _activeShipment!.fiscalAccessKey,
              fiscalIntakeStatus: _activeShipment!.fiscalIntakeStatus,
              deliveryAttemptsCount: _activeShipment!.deliveryAttemptsCount,
              destinationAddress: _activeShipment!.destinationAddress,
              estimatedDeliveryTime: _activeShipment!.estimatedDeliveryTime,
              createdAt: _activeShipment!.createdAt,
              routeHistory: _activeShipment!.routeHistory,
            );
            _activeShipment = updated;
            final idx = _allAssignedShipments.indexWhere((s) => s.id == updated.id);
            if (idx != -1) {
              _allAssignedShipments[idx] = updated;
            }
          });
        },
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    if (_isLoading) {
      return const Center(child: CircularProgressIndicator(color: AppColors.primary));
    }

    return Center(
      child: Container(
        constraints: const BoxConstraints(maxWidth: 520),
        padding: const EdgeInsets.symmetric(horizontal: 20, vertical: 24),
        child: SingleChildScrollView(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              // Courier Driver Cockpit Header
              Container(
                padding: const EdgeInsets.all(18),
                decoration: BoxDecoration(
                  color: AppColors.surface,
                  borderRadius: BorderRadius.circular(14),
                  border: Border.all(color: AppColors.border),
                ),
                child: Row(
                  children: [
                    CircleAvatar(
                      radius: 24,
                      backgroundColor: AppColors.primaryGlow,
                      child: Icon(Icons.two_wheeler, color: AppColors.primaryHover, size: 24),
                    ),
                    const SizedBox(width: 14),
                    Expanded(
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          Wrap(
                            crossAxisAlignment: WrapCrossAlignment.center,
                            spacing: 8,
                            children: [
                              Text(UserSessionController.instance.currentUser.name, style: AppTypography.h3.copyWith(fontSize: 16)),
                            ],
                          ),
                        ],
                      ),
                    ),
                    IconButton(
                      icon: Icon(
                        _isTelemetryActive ? Icons.sensors : Icons.sensors_off,
                        color: _isTelemetryActive ? AppColors.success : AppColors.textMuted,
                      ),
                      tooltip: _browserPreview ? 'Tracking preview' : (_isTelemetryActive ? 'Telemetry Running' : 'Telemetry Paused'),
                      onPressed: _browserPreview ? null : _toggleTelemetry,
                    ),
                  ],
                ),
              ),

               const SizedBox(height: 18),

              if (_allAssignedShipments.isEmpty) ...[
                Container(
                  padding: const EdgeInsets.all(28),
                  decoration: BoxDecoration(
                    color: AppColors.surface,
                    borderRadius: BorderRadius.circular(14),
                    border: Border.all(color: AppColors.border),
                  ),
                  child: Center(
                    child: Column(
                      mainAxisSize: MainAxisSize.min,
                      children: [
                        Icon(Icons.inbox_outlined, size: 48, color: AppColors.textMuted),
                        const SizedBox(height: 12),
                        Text('No Parcels Assigned', style: AppTypography.h3),
                        const SizedBox(height: 6),
                        Text(
                          'No active shipments or manifests are dispatched to this courier route.',
                          style: AppTypography.bodySmall,
                          textAlign: TextAlign.center,
                        ),
                        const SizedBox(height: 18),
                        ElevatedButton.icon(
                          style: ElevatedButton.styleFrom(
                            backgroundColor: AppColors.primary,
                            foregroundColor: Colors.white,
                            padding: const EdgeInsets.symmetric(horizontal: 18, vertical: 12),
                          ),
                          icon: const Icon(Icons.dataset_linked, size: 18),
                          label: const Text('Seed Enterprise Data'),
                          onPressed: () async {
                            setState(() => _isLoading = true);
                            await DatabaseApi(transport: _api.transport).seedEnterpriseData();
                            await _loadCourierAssignment();
                          },
                        ),
                      ],
                    ),
                  ),
                ),
              ] else ...[
                // View Mode Selector (Active Stop vs Manifest Route)
              Container(
                decoration: BoxDecoration(
                  color: AppColors.surface,
                  borderRadius: BorderRadius.circular(10),
                  border: Border.all(color: AppColors.border),
                ),
                child: Row(
                  children: [
                    Expanded(
                      child: InkWell(
                        onTap: () => setState(() => _selectedViewTab = 0),
                        borderRadius: const BorderRadius.horizontal(left: Radius.circular(10)),
                        child: Container(
                          padding: const EdgeInsets.symmetric(vertical: 10),
                          decoration: BoxDecoration(
                            color: _selectedViewTab == 0 ? AppColors.surfaceElevated : Colors.transparent,
                            borderRadius: const BorderRadius.horizontal(left: Radius.circular(10)),
                            border: _selectedViewTab == 0 ? Border.all(color: AppColors.primary.withValues(alpha: 0.5)) : null,
                          ),
                          child: Row(
                            mainAxisAlignment: MainAxisAlignment.center,
                            children: [
                              Icon(Icons.navigation_outlined, size: 16, color: _selectedViewTab == 0 ? AppColors.primary : AppColors.textMuted),
                              const SizedBox(width: 8),
                              Text(
                                'Active Stop',
                                style: AppTypography.bodySmall.copyWith(
                                  fontWeight: _selectedViewTab == 0 ? FontWeight.bold : FontWeight.normal,
                                  color: _selectedViewTab == 0 ? Colors.white : AppColors.textMuted,
                                ),
                              ),
                            ],
                          ),
                        ),
                      ),
                    ),
                    Expanded(
                      child: InkWell(
                        onTap: () => setState(() => _selectedViewTab = 1),
                        borderRadius: const BorderRadius.horizontal(right: Radius.circular(10)),
                        child: Container(
                          padding: const EdgeInsets.symmetric(vertical: 10),
                          decoration: BoxDecoration(
                            color: _selectedViewTab == 1 ? AppColors.surfaceElevated : Colors.transparent,
                            borderRadius: const BorderRadius.horizontal(right: Radius.circular(10)),
                            border: _selectedViewTab == 1 ? Border.all(color: AppColors.primary.withValues(alpha: 0.5)) : null,
                          ),
                          child: Row(
                            mainAxisAlignment: MainAxisAlignment.center,
                            children: [
                              Icon(Icons.format_list_numbered, size: 16, color: _selectedViewTab == 1 ? AppColors.primary : AppColors.textMuted),
                              const SizedBox(width: 8),
                              Text(
                                'Manifest (${_activeManifest?.completedStops ?? 0}/${_activeManifest?.totalStops ?? 0})',
                                style: AppTypography.bodySmall.copyWith(
                                  fontWeight: _selectedViewTab == 1 ? FontWeight.bold : FontWeight.normal,
                                  color: _selectedViewTab == 1 ? Colors.white : AppColors.textMuted,
                                ),
                              ),
                            ],
                          ),
                        ),
                      ),
                    ),
                  ],
                ),
              ),

              const SizedBox(height: 18),

              // Assigned Parcels Switcher on Courier Run
              if (_allAssignedShipments.length > 1) ...[
                Text(
                  'SELECT ASSIGNED PARCEL FOR HANDOVER',
                  style: AppTypography.caption.copyWith(fontSize: 10, letterSpacing: 1.0, fontWeight: FontWeight.bold),
                ),
                const SizedBox(height: 8),
                SizedBox(
                  height: 38,
                  child: ListView.separated(
                    scrollDirection: Axis.horizontal,
                    itemCount: _allAssignedShipments.length,
                    separatorBuilder: (_, _) => const SizedBox(width: 8),
                    itemBuilder: (context, idx) {
                      final s = _allAssignedShipments[idx];
                      final isSelected = _activeShipment?.id == s.id;
                      return ChoiceChip(
                        selected: isSelected,
                        selectedColor: AppColors.primary,
                        backgroundColor: AppColors.surfaceElevated,
                        labelStyle: TextStyle(
                          color: isSelected ? Colors.white : AppColors.textPrimary,
                          fontWeight: isSelected ? FontWeight.bold : FontWeight.normal,
                          fontSize: 12,
                        ),
                        label: Text('${s.carrierName} • ${s.trackingNumber}'),
                        onSelected: (val) {
                          if (val) {
                            setState(() => _activeShipment = s);
                          }
                        },
                      );
                    },
                  ),
                ),
                const SizedBox(height: 14),
              ],

              if (_selectedViewTab == 0) ...[
                // Active Delivery Destination Card
                Container(
                  padding: const EdgeInsets.all(20),
                  decoration: BoxDecoration(
                    color: AppColors.surfaceElevated,
                    borderRadius: BorderRadius.circular(14),
                    border: Border.all(color: AppColors.primary.withValues(alpha: 0.3)),
                  ),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Wrap(
                        alignment: WrapAlignment.spaceBetween,
                        crossAxisAlignment: WrapCrossAlignment.center,
                        spacing: 8,
                        runSpacing: 4,
                        children: [
                          Text('CURRENT STOP & DESTINATION', style: AppTypography.caption.copyWith(fontSize: 10, letterSpacing: 1.2, fontWeight: FontWeight.bold)),
                          if (_activeShipment != null) StatusBadge(status: _activeShipment!.status),
                        ],
                      ),
                      const SizedBox(height: 12),
                      Text(
                        _activeShipment?.destinationAddress ?? 'Av. Paulista, 1578 - Bela Vista, São Paulo - SP',
                        style: AppTypography.h2.copyWith(fontSize: 17),
                      ),
                      const SizedBox(height: 4),
                      Text(
                        'Carrier: ${_activeShipment?.carrierName ?? "Loggi Express Direct"} • Client Doorstep Verification',
                        style: AppTypography.bodySmall.copyWith(color: AppColors.textSecondary),
                      ),
                      const SizedBox(height: 12),
                      Divider(color: AppColors.border, height: 1),
                      const SizedBox(height: 12),
                      Row(
                        mainAxisAlignment: MainAxisAlignment.spaceBetween,
                        children: [
                          Column(
                            crossAxisAlignment: CrossAxisAlignment.start,
                            children: [
                              Text('RECIPIENT', style: AppTypography.caption.copyWith(fontSize: 9, color: AppColors.textMuted)),
                              const SizedBox(height: 2),
                              Text('Maria Eduarda Santos', style: AppTypography.bodySmall.copyWith(fontWeight: FontWeight.w600)),
                            ],
                          ),
                          Column(
                            crossAxisAlignment: CrossAxisAlignment.end,
                            children: [
                              Text('ORDER CODE', style: AppTypography.caption.copyWith(fontSize: 9, color: AppColors.textMuted)),
                              const SizedBox(height: 2),
                              Text(
                                _activeShipment?.trackingNumber ?? 'OE-BR-0001',
                                style: AppTypography.mono.copyWith(fontSize: 12, fontWeight: FontWeight.bold, color: AppColors.primaryHover),
                              ),
                            ],
                          ),
                        ],
                      ),
                    ],
                  ),
                ),

                const SizedBox(height: 18),

                // Telemetry Telemetry Gauges Card
                Container(
                  padding: const EdgeInsets.all(18),
                  decoration: BoxDecoration(
                    color: AppColors.surface,
                    borderRadius: BorderRadius.circular(14),
                    border: Border.all(color: AppColors.border),
                  ),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Wrap(
                        alignment: WrapAlignment.spaceBetween,
                        crossAxisAlignment: WrapCrossAlignment.center,
                        spacing: 8,
                        runSpacing: 4,
                        children: [
                          Text(
                  _gpsMessage ?? (_browserPreview ? 'BROWSER TRACKING PREVIEW' : 'LIVE DEVICE GPS'),
                  style: AppTypography.caption.copyWith(fontSize: 10, letterSpacing: 1.0, fontWeight: FontWeight.bold),
                ),
                          Text(_browserPreview ? 'Device GPS inactive' : '$_pingsSent pings streamed', style: AppTypography.mono.copyWith(fontSize: 11, color: AppColors.success)),
                        ],
                      ),
                      const SizedBox(height: 16),
                      Row(
                        children: [
                          Expanded(
                            child: _buildTelemetryMetric('SPEED', '${_currentSpeed.toStringAsFixed(0)} km/h', Icons.speed),
                          ),
                          const SizedBox(width: 12),
                          Expanded(
                            child: _buildTelemetryMetric('HEADING', '${_currentHeading.toStringAsFixed(0)}° SE', Icons.explore_outlined),
                          ),
                          const SizedBox(width: 12),
                          Expanded(
                            child: _buildTelemetryMetric(
                      'LAT/LON',
                      '${_currentLat.toStringAsFixed(3)}, ${_currentLon.toStringAsFixed(3)}',
                      Icons.location_on_outlined,
                    ),
                          ),
                        ],
                      ),
                    ],
                  ),
                ),

                const SizedBox(height: 18),

                // Mini Live Radar Map
                if (_activeShipment != null)
                  ClipRRect(
                    borderRadius: BorderRadius.circular(14),
                    child: SizedBox(
                      height: 180,
                      child: LiveRadarMap(
                        shipment: _activeShipment!,
                      ),
                    ),
                  ),

                const SizedBox(height: 24),

                // Delivery Action Button
                if (_activeShipment?.status != 'Delivered')
                  ElevatedButton(
                    style: ElevatedButton.styleFrom(
                      backgroundColor: AppColors.primary,
                      foregroundColor: Colors.white,
                      padding: const EdgeInsets.symmetric(vertical: 18),
                      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
                      elevation: 0,
                    ),
                    onPressed: _openHandoverDialog,
                    child: Wrap(
                      alignment: WrapAlignment.center,
                      crossAxisAlignment: WrapCrossAlignment.center,
                      spacing: 10,
                      children: [
                        const Icon(Icons.pin_outlined, size: 20),
                        Text(
                          'HANDOVER PARCEL & VERIFY CLIENT PIN',
                          style: AppTypography.bodyMedium.copyWith(color: Colors.white, fontWeight: FontWeight.bold, letterSpacing: 0.5),
                        ),
                      ],
                    ),
                  )
                else
                  Container(
                    padding: const EdgeInsets.symmetric(vertical: 18),
                    decoration: BoxDecoration(
                      color: AppColors.successGlow,
                      borderRadius: BorderRadius.circular(12),
                      border: Border.all(color: AppColors.success.withValues(alpha: 0.4)),
                    ),
                    child: Row(
                      mainAxisAlignment: MainAxisAlignment.center,
                      children: [
                        Icon(Icons.check_circle, color: AppColors.success, size: 22),
                        const SizedBox(width: 10),
                        Text(
                          'DELIVERY COMPLETE • PIN VERIFIED',
                          style: AppTypography.bodyMedium.copyWith(color: AppColors.success, fontWeight: FontWeight.bold, letterSpacing: 0.5),
                        ),
                      ],
                    ),
                  ),
              ] else ...[
                _buildManifestRouteView(),
              ],
            ],
          ],
          ),
        ),
      ),
    );
  }

  Widget _buildManifestRouteView() {
    if (_activeManifest == null) {
      return Container(
        padding: const EdgeInsets.all(24),
        decoration: BoxDecoration(
          color: AppColors.surface,
          borderRadius: BorderRadius.circular(14),
          border: Border.all(color: AppColors.border),
        ),
        child: Column(
          children: [
            Icon(Icons.assignment_outlined, size: 36, color: AppColors.textMuted),
            const SizedBox(height: 12),
            Text('No active delivery manifest assigned.', style: AppTypography.bodyMedium),
          ],
        ),
      );
    }

    final manifest = _activeManifest!;
    final progress = manifest.progressPercentage;

    return Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      children: [
        // Manifest Overview Card
        Container(
          padding: const EdgeInsets.all(18),
          decoration: BoxDecoration(
            color: AppColors.surfaceElevated,
            borderRadius: BorderRadius.circular(14),
            border: Border.all(color: AppColors.border),
          ),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Wrap(
                alignment: WrapAlignment.spaceBetween,
                crossAxisAlignment: WrapCrossAlignment.center,
                spacing: 8,
                runSpacing: 4,
                children: [
                  Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text('DELIVERY MANIFEST / ROMANEIO', style: AppTypography.caption.copyWith(fontSize: 10, letterSpacing: 1.0, fontWeight: FontWeight.bold)),
                      const SizedBox(height: 2),
                      Text(manifest.manifestNumber, style: AppTypography.code.copyWith(fontSize: 16, fontWeight: FontWeight.bold, color: AppColors.primaryHover)),
                    ],
                  ),
                  StatusBadge(status: manifest.status),
                ],
              ),
              if (manifest.notes != null) ...[
                const SizedBox(height: 8),
                Text(manifest.notes!, style: AppTypography.bodySmall.copyWith(color: AppColors.textSecondary)),
              ],
              const SizedBox(height: 14),
              Row(
                mainAxisAlignment: MainAxisAlignment.spaceBetween,
                children: [
                  Text('Progress: ${manifest.completedStops}/${manifest.totalStops} Completed', style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold)),
                  Text('${(progress * 100).toInt()}%', style: AppTypography.caption.copyWith(color: AppColors.primaryHover, fontWeight: FontWeight.bold)),
                ],
              ),
              const SizedBox(height: 6),
              ClipRRect(
                borderRadius: BorderRadius.circular(4),
                child: LinearProgressIndicator(
                  value: progress,
                  backgroundColor: AppColors.surface,
                  valueColor: const AlwaysStoppedAnimation<Color>(AppColors.primary),
                  minHeight: 6,
                ),
              ),
              if (manifest.status == 'Draft') ...[
                const SizedBox(height: 14),
                SizedBox(
                  width: double.infinity,
                  child: ElevatedButton.icon(
                    onPressed: () async {
                      final updated = await _api.manifests.dispatchDeliveryManifest(manifest.id);
                      if (updated != null) setState(() => _activeManifest = updated);
                    },
                    icon: const Icon(Icons.send_outlined, size: 16),
                    label: const Text('Dispatch Manifest & Start Run'),
                  ),
                ),
              ],
            ],
          ),
        ),

        const SizedBox(height: 18),

        Text('SEQUENCED STOPS ITINERARY', style: AppTypography.caption.copyWith(letterSpacing: 1.0, fontWeight: FontWeight.bold)),
        const SizedBox(height: 10),

        ...manifest.stops.map((stop) {
          return Container(
            margin: const EdgeInsets.only(bottom: 12),
            padding: const EdgeInsets.all(16),
            decoration: BoxDecoration(
              color: AppColors.surface,
              borderRadius: BorderRadius.circular(12),
              border: Border.all(
                color: stop.isCompleted ? AppColors.success.withValues(alpha: 0.3) : AppColors.border,
              ),
            ),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Row(
                  children: [
                    Container(
                      width: 28,
                      height: 28,
                      decoration: BoxDecoration(
                        color: stop.isCompleted ? AppColors.success : AppColors.surfaceElevated,
                        borderRadius: BorderRadius.circular(14),
                        border: Border.all(color: stop.isCompleted ? AppColors.success : AppColors.primary),
                      ),
                      alignment: Alignment.center,
                      child: stop.isCompleted
                          ? const Icon(Icons.check, size: 16, color: Colors.white)
                          : Text(stop.sequenceOrder.toString(), style: AppTypography.caption.copyWith(color: Colors.white, fontWeight: FontWeight.bold)),
                    ),
                    const SizedBox(width: 12),
                    Expanded(
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          Text(stop.recipientName ?? 'Recipient #${stop.sequenceOrder}', style: AppTypography.bodyMedium.copyWith(fontWeight: FontWeight.w600)),
                          Text(stop.trackingNumber ?? 'OE-PARCEL', style: AppTypography.caption.copyWith(color: AppColors.textMuted)),
                        ],
                      ),
                    ),
                    StatusBadge(status: stop.isCompleted ? 'Delivered' : (manifest.status == 'Dispatched' ? 'InTransit' : 'Pending')),
                  ],
                ),
                const SizedBox(height: 10),
                Text(stop.address ?? 'Endereço registrado na remessa', style: AppTypography.bodySmall.copyWith(color: AppColors.textSecondary)),
                if (!stop.isCompleted && manifest.status == 'Dispatched' &&
                    _allAssignedShipments.any((s) => s.id == stop.shipmentId && s.status == 'Delivered')) ...[
                  const SizedBox(height: 12),
                  SizedBox(
                    width: double.infinity,
                    child: OutlinedButton.icon(
                      icon: const Icon(Icons.check_circle_outline, size: 16),
                      label: const Text('Complete Stop with POD'),
                      onPressed: () async {
                        final updated = await _api.manifests.completeManifestStop(manifest.id, stop.shipmentId);
                        if (updated == null) return;
                        setState(() => _activeManifest = updated);
                        if (mounted) {
                          ScaffoldMessenger.of(context).showSnackBar(
                            SnackBar(content: Text('Stop #${stop.sequenceOrder} marked completed!')),
                          );
                        }
                      },
                    ),
                  ),
                ],
              ],
            ),
          );
        }),
      ],
    );
  }

  Widget _buildTelemetryMetric(String label, String value, IconData icon) {
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 12),
      decoration: BoxDecoration(
        color: AppColors.voidBackground,
        borderRadius: BorderRadius.circular(8),
        border: Border.all(color: AppColors.border),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            children: [
              Icon(icon, size: 14, color: AppColors.primaryHover),
              const SizedBox(width: 4),
              Text(label, style: AppTypography.caption.copyWith(fontSize: 9, color: AppColors.textMuted)),
            ],
          ),
          const SizedBox(height: 6),
          Text(value, style: AppTypography.mono.copyWith(fontSize: 13, fontWeight: FontWeight.bold, color: AppColors.textPrimary)),
        ],
      ),
    );
  }
}
