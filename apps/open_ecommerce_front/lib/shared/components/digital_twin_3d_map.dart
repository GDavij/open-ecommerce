import 'dart:async';
import 'dart:convert';
import 'dart:math' as math;
import 'package:flutter/gestures.dart';
import 'package:flutter/material.dart';
import 'package:http/http.dart' as http;
import '../../core/auth/permission_service.dart';
import '../../core/models/shipment_model.dart';
import 'package:open_ecommerce_front/domains/administration/data/services/database_api.dart';
import '../../core/theme/app_colors.dart';
import '../../core/theme/app_typography.dart';
import '../../core/theme/app_theme.dart';

/// Represents a 3D building block or landmark in São Paulo
class Building3D {
  final String name;
  final double x; // normalized world X (-1.0 to 1.0)
  final double y; // normalized world Y (-1.0 to 1.0)
  final double width;
  final double depth;
  final double height; // 3D elevation
  final Color color;
  final String district;

  const Building3D({
    required this.name,
    required this.x,
    required this.y,
    required this.width,
    required this.depth,
    required this.height,
    required this.color,
    required this.district,
  });
}

/// Represents a 3D delivery stop waypoint
class Stop3D {
  final String code;
  final String title;
  final String address;
  final double x;
  final double y;
  final double elevation;
  final String status;
  final bool isHub;

  const Stop3D({
    required this.code,
    required this.title,
    required this.address,
    required this.x,
    required this.y,
    this.elevation = 0.0,
    required this.status,
    this.isHub = false,
  });
}

class DigitalTwin3dMap extends StatefulWidget {
  final String? selectedTrackingNumber;
  final ShipmentModel? selectedShipment;
  final List<ShipmentModel>? allShipments;
  final VoidCallback? onHandoverRequested;
  final ValueChanged<ShipmentModel>? onShipmentSelected;
  final VoidCallback? onSeedRequested;

  const DigitalTwin3dMap({
    super.key,
    this.selectedTrackingNumber,
    this.selectedShipment,
    this.allShipments,
    this.onHandoverRequested,
    this.onShipmentSelected,
    this.onSeedRequested,
  });

  @override
  State<DigitalTwin3dMap> createState() => _DigitalTwin3dMapState();
}

class _DigitalTwin3dMapState extends State<DigitalTwin3dMap> with SingleTickerProviderStateMixin {
  late AnimationController _animController;

  // Selected Carrier Override for Multi-Shipper Switching
  String? _selectedCarrierOverride;

  bool get _canVerifyHandover {
    try {
      return UserSessionController.instance.currentUser.hasPermission(AppPermission.shippingVerifyDelivery);
    } catch (_) {
      return true;
    }
  }

  // 3D Camera Orbit & Pan Parameters
  double _pitch = 52.0 * (math.pi / 180.0); // 52 degrees tilt
  double _yaw = -35.0 * (math.pi / 180.0); // -35 degrees azimuth
  double _zoom = 1.0;
  Offset _panOffset = Offset.zero;
  bool _isPanMode = false;
  bool _autoOrbit = false;
  bool _showAerialDrones = true;
  bool _showBuildingLabels = true;
  bool _isChipsStripVisible = true;

  // Selection & Hit-Testing State
  Stop3D? _selectedStop;
  Building3D? _selectedBuilding;
  bool _isVehicleSelected = true;
  Stop3D? _hoveredStop;
  bool _isHoveringVehicle = false;

  // Digital Twin Microservice Bridge State
  bool _isTwinConnected = false;
  bool _isTwinEnabled = true;
  int _twinPacketsCount = 0;
  double _twinSpeed = 42.0;
  double _twinHeading = 215.0;
  double _twinAltitude = 765.0;
  String _twinNearestStop = 'MASP / Av. Paulista 1578';
  int _twinInventoryUnits = 226;
  Timer? _twinPollTimer;

  // Simulation Vehicle Position along Route (t from 0.0 to 1.0)
  double _routeT = 0.28;
  int _droneTPhase = 0;

  // Dynamic route and stops bound to selected shipment
  List<Offset> _routePath = [];
  List<Stop3D> _stops = [];

  // 3D Landmarks / Financial District Buildings & Enterprise Hubs
  final List<Building3D> _buildings = const [
    Building3D(
      name: 'CD-01 Mega-Fulfillment Hub',
      x: -0.75,
      y: -0.65,
      width: 0.18,
      depth: 0.16,
      height: 42.0,
      color: Color(0xFF6366F1),
      district: 'Mooca',
    ),
    Building3D(
      name: 'CD-02 Regional Campinas',
      x: -0.85,
      y: 0.45,
      width: 0.16,
      depth: 0.14,
      height: 36.0,
      color: Color(0xFF3B82F6),
      district: 'Campinas RMC',
    ),
    Building3D(
      name: 'CD-03 Air Cargo Guarulhos',
      x: 0.20,
      y: -0.80,
      width: 0.18,
      depth: 0.14,
      height: 44.0,
      color: Color(0xFF06B6D4),
      district: 'Guarulhos Airport',
    ),
    Building3D(
      name: 'XD-01 Cross-Dock ABC',
      x: -0.45,
      y: 0.75,
      width: 0.14,
      depth: 0.12,
      height: 30.0,
      color: Color(0xFF10B981),
      district: 'SBC Anchieta',
    ),
    Building3D(
      name: 'XD-02 Cross-Dock Osasco',
      x: 0.75,
      y: -0.25,
      width: 0.14,
      depth: 0.12,
      height: 32.0,
      color: Color(0xFFF59E0B),
      district: 'Osasco Castello',
    ),
    Building3D(
      name: 'MASP (Av. Paulista 1578)',
      x: -0.15,
      y: -0.10,
      width: 0.14,
      depth: 0.08,
      height: 65.0,
      color: Color(0xFFEF4444),
      district: 'Bela Vista',
    ),
    Building3D(
      name: 'FIESP Center',
      x: -0.12,
      y: -0.18,
      width: 0.10,
      depth: 0.10,
      height: 90.0,
      color: Color(0xFF3B82F6),
      district: 'Cerqueira César',
    ),
    Building3D(
      name: 'Faria Lima Financial Tower',
      x: 0.40,
      y: 0.40,
      width: 0.12,
      depth: 0.12,
      height: 120.0,
      color: Color(0xFF10B981),
      district: 'Itaim Bibi',
    ),
    Building3D(
      name: 'Berrini WTC Skyscraper',
      x: 0.75,
      y: 0.70,
      width: 0.14,
      depth: 0.14,
      height: 140.0,
      color: Color(0xFF8B5CF6),
      district: 'Brooklin',
    ),
    Building3D(
      name: 'Vila Olímpia Tech Park',
      x: 0.58,
      y: 0.52,
      width: 0.11,
      depth: 0.11,
      height: 75.0,
      color: Color(0xFFF59E0B),
      district: 'Vila Olímpia',
    ),
  ];

  String get _activeCarrierName {
    if (_selectedCarrierOverride != null) return _selectedCarrierOverride!;
    final shipment = widget.selectedShipment;
    if (shipment != null) return shipment.carrierName;
    return 'Loggi Express Direct';
  }

  ShipmentModel? get _activeShipment {
    final carrier = _activeCarrierName.toLowerCase();
    if (widget.allShipments != null && widget.allShipments!.isNotEmpty) {
      final key = carrier.contains('total') ? 'total' : (carrier.contains('sequoia') ? 'sequoia' : 'loggi');
      return widget.allShipments!.firstWhere(
        (s) => s.carrierName.toLowerCase().contains(key),
        orElse: () => widget.selectedShipment ?? widget.allShipments!.first,
      );
    }
    return widget.selectedShipment;
  }

  void _selectCarrier(String carrierName) {
    setState(() {
      _selectedCarrierOverride = carrierName;
      _routePath = _getRoutePathForCarrier();
      _stops = _getStopsForCarrier();
      _selectedStop = null;
      _selectedBuilding = null;
      _isVehicleSelected = true;
      _routeT = 0.35;
      final matchedShipment = _activeShipment;
      if (matchedShipment != null) {
        widget.onShipmentSelected?.call(matchedShipment);
      }
      final path = _routePath;
      if (path.isNotEmpty) {
        final mid = path[path.length ~/ 2];
        _focusCameraOn(mid.dx, mid.dy);
      }
    });
  }

  String get _activeVehicleBadge {
    final carrier = _activeCarrierName.toLowerCase();
    if (carrier.contains('total')) return 'TOTAL EXP #02';
    if (carrier.contains('sequoia')) return 'SEQUOIA #03';
    return 'FLEET VAN #01';
  }

  Color get _activeVehicleColor {
    final carrier = _activeCarrierName.toLowerCase();
    if (carrier.contains('total')) return const Color(0xFF3B82F6);
    if (carrier.contains('sequoia')) return const Color(0xFF10B981);
    return const Color(0xFFEF4444);
  }

  String get _activeVehiclePlate {
    final carrier = _activeCarrierName.toLowerCase();
    if (carrier.contains('total')) return 'SP-7F42';
    if (carrier.contains('sequoia')) return 'BR-9K88';
    return 'BRA-2E19';
  }

  String get _activeVehicleModel {
    final carrier = _activeCarrierName.toLowerCase();
    if (carrier.contains('total')) return 'Iveco Daily 35S14 Direct';
    if (carrier.contains('sequoia')) return 'Volvo FH 540 Intermodal';
    return 'Sprinter Delivery Cargo';
  }

  String get _activeTrackingNumber {
    final shipment = _activeShipment;
    if (shipment != null) return shipment.trackingNumber;
    final carrier = _activeCarrierName.toLowerCase();
    if (carrier.contains('total')) return 'OE-BR-883109-SP';
    if (carrier.contains('sequoia')) return 'OE-BR-772091-SP';
    return widget.selectedTrackingNumber ?? 'OE-BR-994120-SP';
  }

  String get _activeDestinationAddress {
    final shipment = _activeShipment;
    if (shipment?.destinationAddress != null) return shipment!.destinationAddress!;
    final carrier = _activeCarrierName.toLowerCase();
    if (carrier.contains('total')) return 'Av. Brigadeiro Faria Lima, 3477 - Itaim Bibi, São Paulo - SP';
    if (carrier.contains('sequoia')) return 'Av. Engenheiro Luís Carlos Berrini, 105 - Cidade Monções, São Paulo - SP';
    return 'Av. Paulista, 1578 - Bela Vista, São Paulo - SP';
  }

  List<Offset> _getRoutePathForCarrier() {
    final carrier = _activeCarrierName.toLowerCase();
    if (carrier.contains('total')) {
      return const [
        Offset(-0.85, 0.45),  // CD-02 Campinas
        Offset(-0.45, 0.20),  // Castello Branco
        Offset(0.05, 0.05),   // Consolação
        Offset(0.20, 0.20),   // Oscar Freire
        Offset(0.40, 0.40),   // Faria Lima Plaza
      ];
    } else if (carrier.contains('sequoia')) {
      return const [
        Offset(0.20, -0.80),  // CD-03 Air Cargo GRU
        Offset(-0.30, -0.60), // Rodovia Dutra
        Offset(-0.75, -0.65), // Mooca Intermodal
        Offset(0.58, 0.52),   // Vila Olímpia
        Offset(0.75, 0.70),   // Berrini WTC Skyscraper
      ];
    }
    return const [
      Offset(-0.75, -0.65), // CD-01 Mooca/Brás
      Offset(-0.55, -0.45), // Av. do Estado
      Offset(-0.35, -0.25), // 23 de Maio
      Offset(-0.15, -0.10), // Av. Paulista / MASP
    ];
  }

  List<Stop3D> _getStopsForCarrier() {
    final carrier = _activeCarrierName.toLowerCase();
    final deliveryStop = carrier.contains('total')
        ? Stop3D(
            code: 'STOP-TOTAL',
            title: 'Faria Lima Financial Tower',
            address: _activeDestinationAddress,
            x: 0.40,
            y: 0.40,
            status: widget.selectedShipment?.status.toUpperCase() ?? 'IN TRANSIT',
          )
        : (carrier.contains('sequoia')
            ? Stop3D(
                code: 'STOP-SEQUOIA',
                title: 'Berrini WTC Skyscraper Delivery',
                address: _activeDestinationAddress,
                x: 0.75,
                y: 0.70,
                status: widget.selectedShipment?.status.toUpperCase() ?? 'DISPATCHED',
              )
            : Stop3D(
                code: 'STOP-01',
                title: 'MASP Paulista Delivery',
                address: _activeDestinationAddress,
                x: -0.15,
                y: -0.10,
                status: widget.selectedShipment?.status.toUpperCase() ?? 'OUT FOR DELIVERY',
              ));

    return [
      const Stop3D(
        code: 'CD-01',
        title: 'Mega-Hub CD-01 Mooca/Brás',
        address: 'Av. do Estado 4500, Mooca',
        x: -0.75,
        y: -0.65,
        status: 'DISPATCHED',
        isHub: true,
      ),
      const Stop3D(
        code: 'CD-02',
        title: 'CD-02 Intermodal Campinas',
        address: 'Rodovia Anhanguera, km 98',
        x: -0.85,
        y: 0.45,
        status: 'ACTIVE',
        isHub: true,
      ),
      const Stop3D(
        code: 'CD-03',
        title: 'CD-03 Air Cargo Guarulhos',
        address: 'Rodovia Hélio Smidt 1000',
        x: 0.20,
        y: -0.80,
        status: 'ACTIVE',
        isHub: true,
      ),
      const Stop3D(
        code: 'XD-01',
        title: 'XD-01 Cross-Dock ABC',
        address: 'Av. Piraporinha 1200, SBC',
        x: -0.45,
        y: 0.75,
        status: 'ACTIVE',
        isHub: true,
      ),
      const Stop3D(
        code: 'XD-02',
        title: 'XD-02 Cross-Dock Osasco',
        address: 'Av. Getúlio Vargas 800',
        x: 0.75,
        y: -0.25,
        status: 'ACTIVE',
        isHub: true,
      ),
      deliveryStop,
    ];
  }

  void _applyActiveShipment() {
    _routePath = _getRoutePathForCarrier();
    _stops = _getStopsForCarrier();
    _selectedStop = _stops.last; // Default to delivery stop
    _isVehicleSelected = false;

    final carrier = _activeCarrierName.toLowerCase();
    if (carrier.contains('total')) {
      _yaw = -65.0 * (math.pi / 180.0);
      _pitch = 48.0 * (math.pi / 180.0);
      _panOffset = const Offset(-40, -30);
      _twinNearestStop = 'Faria Lima Tower / Av. Brig. Faria Lima 3477';
      _twinSpeed = 62.0;
      _twinHeading = 175.0;
    } else if (carrier.contains('sequoia')) {
      _yaw = -20.0 * (math.pi / 180.0);
      _pitch = 55.0 * (math.pi / 180.0);
      _panOffset = const Offset(-80, -60);
      _twinNearestStop = 'Berrini WTC / Av. Eng. Luís Carlos Berrini 105';
      _twinSpeed = 0.0;
      _twinHeading = 0.0;
    } else {
      _yaw = -35.0 * (math.pi / 180.0);
      _pitch = 52.0 * (math.pi / 180.0);
      _panOffset = const Offset(30, 20);
      _twinNearestStop = 'MASP / Av. Paulista 1578';
      _twinSpeed = 38.5;
      _twinHeading = 215.0;
    }
  }

  @override
  void initState() {
    super.initState();
    _applyActiveShipment();
    final isTesting = WidgetsBinding.instance.runtimeType.toString().contains('Test');
    _animController = AnimationController(vsync: this, duration: const Duration(seconds: 12))
      ..addListener(_onAnimationTick);
    if (!isTesting) {
      _animController.repeat();
      _pollTwinStatus();
      _twinPollTimer = Timer.periodic(const Duration(milliseconds: 1400), (_) => _pollTwinStatus());
    }
  }

  @override
  void didUpdateWidget(DigitalTwin3dMap oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (widget.selectedShipment?.id != oldWidget.selectedShipment?.id ||
        widget.selectedTrackingNumber != oldWidget.selectedTrackingNumber) {
      setState(() {
        _applyActiveShipment();
      });
    }
  }

  @override
  void dispose() {
    _animController.dispose();
    _twinPollTimer?.cancel();
    super.dispose();
  }

  void _onAnimationTick() {
    if (_autoOrbit) {
      setState(() {
        _yaw += 0.006;
        if (_yaw > math.pi * 2) _yaw -= math.pi * 2;
      });
    }

    // Smoothly animate local vehicle along the route when twin is active
    if (_isTwinEnabled) {
      setState(() {
        _routeT += 0.0012;
        if (_routeT > 1.0) _routeT = 0.0;
        _droneTPhase = (_droneTPhase + 1) % 360;
      });
    }
  }

  Future<void> _pollTwinStatus() async {
    try {
      final res = await http.get(Uri.parse('http://localhost:5050/api/status')).timeout(const Duration(milliseconds: 900));
      if (res.statusCode == 200 && mounted) {
        final data = jsonDecode(res.body);
        setState(() {
          _isTwinConnected = true;
          _isTwinEnabled = data['enabled'] ?? true;
          _twinPacketsCount = data['totalPacketsEmitted'] ?? 0;
          final carrierKey = _activeCarrierName.toLowerCase();
          Map<String, dynamic>? carrierTelemetry;
          if (data['carriers'] is Map) {
            final carriersMap = data['carriers'] as Map<String, dynamic>;
            if (carrierKey.contains('total')) {
              carrierTelemetry = carriersMap['total'] as Map<String, dynamic>?;
            } else if (carrierKey.contains('sequoia')) {
              carrierTelemetry = carriersMap['sequoia'] as Map<String, dynamic>?;
            } else {
              carrierTelemetry = carriersMap['loggi'] as Map<String, dynamic>?;
            }
          }
          final telemetry = carrierTelemetry ?? (data['telemetry'] as Map<String, dynamic>?);
          if (telemetry != null) {
            _twinSpeed = (telemetry['speedKmh'] as num?)?.toDouble() ?? _twinSpeed;
            _twinHeading = (telemetry['headingDegrees'] as num?)?.toDouble() ?? _twinHeading;
            _twinAltitude = (telemetry['altitudeMeters'] as num?)?.toDouble() ?? _twinAltitude;
            _twinNearestStop = (telemetry['nearestStop'] as String?) ?? _twinNearestStop;
          }
          if (data['stockSummary'] != null) {
            _twinInventoryUnits = (data['stockSummary']['currentInventoryUnits'] as num?)?.toInt() ?? 226;
          }
        });
        return;
      }
    } catch (_) {}

    if (mounted && _isTwinConnected) {
      setState(() => _isTwinConnected = false);
    }
  }

  Future<void> _toggleTwinMasterSwitch() async {
    final nextState = !_isTwinEnabled;
    try {
      await http.post(
        Uri.parse('http://localhost:5050/api/toggle'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({'enabled': nextState}),
      );
    } catch (_) {}

    if (mounted) {
      setState(() => _isTwinEnabled = nextState);
    }
  }

  Future<void> _seedStockBurst() async {
    try {
      await http.post(
        Uri.parse('http://localhost:5050/api/seed-stock'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({'multiplier': 1.5}),
      );
      _pollTwinStatus();
    } catch (_) {}

    if (mounted) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(
          content: Text('⚡ Digital Twin: Injected +75 Hardware Stock Units into Warehouse!'),
          duration: Duration(seconds: 2),
        ),
      );
    }
  }

  Offset _interpolateRoute(double t) {
    if (_routePath.isEmpty) return Offset.zero;
    if (_routePath.length == 1) return _routePath.first;

    final scaled = t * (_routePath.length - 1);
    final idx = scaled.floor().clamp(0, _routePath.length - 2);
    final localT = scaled - idx;

    final p1 = _routePath[idx];
    final p2 = _routePath[idx + 1];
    return Offset(
      p1.dx + (p2.dx - p1.dx) * localT,
      p1.dy + (p2.dy - p1.dy) * localT,
    );
  }

  /// Coordinate projection matching the 3D Painter for tap and hover hit-testing
  Offset _projectCoord(double wx, double wy, double wz, Size size) {
    final cx = size.width / 2 + _panOffset.dx;
    final cy = size.height / 2 + _panOffset.dy;
    final scale = math.min(size.width, size.height) * 0.52 * _zoom;

    final cosYaw = math.cos(_yaw);
    final sinYaw = math.sin(_yaw);
    final rotX = wx * cosYaw - wy * sinYaw;
    final rotY = wx * sinYaw + wy * cosYaw;

    final cosPitch = math.cos(_pitch);
    final sinPitch = math.sin(_pitch);

    final screenX = cx + rotX * scale;
    final screenY = cy + (rotY * cosPitch * scale) - (wz * sinPitch * 0.45 * _zoom);

    return Offset(screenX, screenY);
  }

  void _handleMapTap(Offset localPos, Size size) {
    // 1. Check all stops & hubs
    Stop3D? closestStop;
    double minStopDist = 32.0;

    for (final s in _stops) {
      final base = _projectCoord(s.x, s.y, 0, size);
      final top = _projectCoord(s.x, s.y, 80.0, size);
      final dBase = (base - localPos).distance;
      final dTop = (top - localPos).distance;
      final d = math.min(dBase, dTop);
      if (d < minStopDist) {
        minStopDist = d;
        closestStop = s;
      }
    }

    if (closestStop != null) {
      setState(() {
        _selectedStop = closestStop;
        _selectedBuilding = null;
        _isVehicleSelected = false;
      });
      return;
    }

    // 2. Check buildings / landmarks
    Building3D? closestBuilding;
    double minBldDist = 36.0;
    for (final b in _buildings) {
      final roofCenter = _projectCoord(b.x, b.y, b.height, size);
      final d = (roofCenter - localPos).distance;
      if (d < minBldDist) {
        minBldDist = d;
        closestBuilding = b;
      }
    }

    if (closestBuilding != null) {
      final matchingStop = _stops.where((s) => closestBuilding!.name.contains(s.code)).firstOrNull;
      setState(() {
        _selectedBuilding = closestBuilding;
        if (matchingStop != null) {
          _selectedStop = matchingStop;
        }
        _isVehicleSelected = false;
      });
      return;
    }

    // 3. Check Courier Vehicle
    final v = _interpolateRoute(_routeT);
    final vPos = _projectCoord(v.dx, v.dy, 8.0, size);
    if ((vPos - localPos).distance < 32.0) {
      setState(() {
        _isVehicleSelected = true;
        _selectedStop = null;
        _selectedBuilding = null;
      });
      return;
    }
  }

  void _handleHover(Offset localPos, Size size) {
    Stop3D? hoverStop;
    for (final s in _stops) {
      final base = _projectCoord(s.x, s.y, 0, size);
      final top = _projectCoord(s.x, s.y, 80.0, size);
      if ((base - localPos).distance < 28.0 || (top - localPos).distance < 28.0) {
        hoverStop = s;
        break;
      }
    }

    final v = _interpolateRoute(_routeT);
    final vPos = _projectCoord(v.dx, v.dy, 8.0, size);
    final isHoverVan = (vPos - localPos).distance < 28.0;

    if (hoverStop != _hoveredStop || isHoverVan != _isHoveringVehicle) {
      setState(() {
        _hoveredStop = hoverStop;
        _isHoveringVehicle = isHoverVan;
      });
    }
  }

  Future<void> _dispatchDroneFromHub(Stop3D hub) async {
    setState(() {
      _showAerialDrones = true;
      _droneTPhase = 0;
    });

    try {
      await http.post(
        Uri.parse('http://localhost:5000/api/shipping/v1/Hubs/hub-${hub.code.toLowerCase()}/dispatch-drone'),
      ).timeout(const Duration(milliseconds: 1200));
    } catch (_) {}

    if (mounted) {
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          content: Text('🚀 Autonomous Cargo Drone Sortie dispatched from ${hub.title}!'),
          backgroundColor: AppColors.primary,
          duration: const Duration(seconds: 3),
        ),
      );
    }
  }

  void _focusCameraOn(double x, double y) {
    setState(() {
      _panOffset = Offset(-x * 120, -y * 80);
      _zoom = 1.35;
      _autoOrbit = false;
    });
  }

  @override
  Widget build(BuildContext context) {
    final isDark = ThemeController.isDark;
    final vehiclePos = _interpolateRoute(_routeT);

    return LayoutBuilder(
      builder: (context, constraints) {
        final canvasSize = Size(constraints.maxWidth, constraints.maxHeight);
        final isMobile = constraints.maxWidth < 650;
        final isTablet = constraints.maxWidth >= 650 && constraints.maxWidth < 1050;

        return ClipRRect(
          borderRadius: BorderRadius.circular(12),
          child: Container(
            color: isDark ? const Color(0xFF060911) : const Color(0xFFF1F5F9),
            child: Stack(
              children: [
                // Interactive 3D Canvas
                Positioned.fill(
                  child: MouseRegion(
                    cursor: (_hoveredStop != null || _isHoveringVehicle)
                        ? SystemMouseCursors.click
                        : (_isPanMode ? SystemMouseCursors.grab : SystemMouseCursors.allScroll),
                    onHover: (event) => _handleHover(event.localPosition, canvasSize),
                    child: Listener(
                      onPointerSignal: (pointerSignal) {
                        if (pointerSignal is PointerScrollEvent) {
                          setState(() {
                            final delta = pointerSignal.scrollDelta.dy;
                            _zoom = (_zoom * (delta > 0 ? 0.92 : 1.08)).clamp(0.5, 3.2);
                          });
                        }
                      },
                      child: GestureDetector(
                        onPanUpdate: (details) {
                          setState(() {
                            if (_isPanMode) {
                              _panOffset += details.delta;
                            } else {
                              _yaw += details.delta.dx * 0.008;
                              _pitch = (_pitch - details.delta.dy * 0.008).clamp(
                                15.0 * (math.pi / 180.0),
                                75.0 * (math.pi / 180.0),
                              );
                            }
                          });
                        },
                        onTapUp: (details) => _handleMapTap(details.localPosition, canvasSize),
                        onDoubleTap: () => setState(() {
                          _panOffset = Offset.zero;
                          _zoom = 1.0;
                          _pitch = 52.0 * (math.pi / 180.0);
                          _yaw = -35.0 * (math.pi / 180.0);
                        }),
                        child: CustomPaint(
                          size: Size.infinite,
                          painter: _DigitalTwin3dPainter(
                            pitch: _pitch,
                            yaw: _yaw,
                            zoom: _zoom,
                            panOffset: _panOffset,
                            isDark: isDark,
                            buildings: _buildings,
                            stops: _stops,
                            routePath: _routePath,
                            vehiclePos: vehiclePos,
                            vehicleHeading: _twinHeading,
                            selectedStop: _selectedStop,
                            selectedBuilding: _selectedBuilding,
                            hoveredStop: _hoveredStop,
                            isVehicleSelected: _isVehicleSelected,
                            isHoveringVehicle: _isHoveringVehicle,
                            showAerialDrones: _showAerialDrones,
                            showBuildingLabels: _showBuildingLabels,
                            dronePhase: _droneTPhase,
                            pulseT: _animController.value,
                            vehicleColor: _activeVehicleColor,
                            vehicleLabel: _activeVehicleBadge,
                          ),
                        ),
                      ),
                    ),
                  ),
                ),

                // Empty Database Standby Overlay
                if (widget.allShipments != null && widget.allShipments!.isEmpty)
                  Center(
                    child: Container(
                      padding: const EdgeInsets.symmetric(horizontal: 24, vertical: 20),
                      constraints: const BoxConstraints(maxWidth: 420),
                      decoration: BoxDecoration(
                        color: (isDark ? const Color(0xFF0C121F) : Colors.white).withValues(alpha: 0.94),
                        borderRadius: BorderRadius.circular(16),
                        border: Border.all(color: AppColors.primary.withValues(alpha: 0.4)),
                        boxShadow: const [
                          BoxShadow(color: Colors.black45, blurRadius: 20, offset: Offset(0, 8)),
                        ],
                      ),
                      child: Column(
                        mainAxisSize: MainAxisSize.min,
                        children: [
                          Container(
                            padding: const EdgeInsets.all(12),
                            decoration: BoxDecoration(
                              color: AppColors.primaryGlow,
                              shape: BoxShape.circle,
                            ),
                            child: const Icon(Icons.hub_outlined, color: AppColors.primary, size: 36),
                          ),
                          const SizedBox(height: 14),
                          Text('3D Fleet Digital Twin • Standby', style: AppTypography.h3),
                          const SizedBox(height: 6),
                          Text(
                            'The enterprise database is in a clean empty state. Seed realistic carrier shipments, hubs, and manifests to activate real-time trajectories.',
                            style: AppTypography.bodySmall,
                            textAlign: TextAlign.center,
                          ),
                          const SizedBox(height: 16),
                          ElevatedButton.icon(
                            style: ElevatedButton.styleFrom(
                              backgroundColor: AppColors.primary,
                              foregroundColor: Colors.white,
                              padding: const EdgeInsets.symmetric(horizontal: 18, vertical: 12),
                              shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(8)),
                            ),
                            icon: const Icon(Icons.dataset_linked, size: 18),
                            label: const Text('Seed Enterprise Fleet Data'),
                            onPressed: () async {
                              if (widget.onSeedRequested != null) {
                                widget.onSeedRequested!();
                              } else {
                                final api = DatabaseApi();
                                final ok = await api.seedEnterpriseData();
                                if (context.mounted) {
                                  ScaffoldMessenger.of(context).showSnackBar(
                                    SnackBar(
                                      content: Text(ok ? 'Enterprise data seeded successfully into PostgreSQL!' : 'Failed to seed data.'),
                                      backgroundColor: ok ? AppColors.success : AppColors.error,
                                    ),
                                  );
                                }
                              }
                            },
                          ),
                        ],
                      ),
                    ),
                  ),

                // Top Row / Header Elements
                      if (isMobile) ...[
                        // Mobile Compact Header
                        Positioned(
                          top: 10,
                          left: 10,
                          right: 10,
                          child: Column(
                            crossAxisAlignment: CrossAxisAlignment.start,
                            mainAxisSize: MainAxisSize.min,
                            children: [
                              Row(
                                children: [
                                  Expanded(child: _buildDigitalTwinStatusPill(isDark, isMobile: true)),
                                  const SizedBox(width: 6),
                                  _buildCameraControlBar(isDark, isMobile: true),
                                ],
                              ),
                              const SizedBox(height: 8),
                              _buildWaypointChipsStrip(isDark, isMobile: true),
                            ],
                          ),
                        ),
                      ] else ...[
                        // Desktop & Tablet Header
                        Positioned(
                          top: isTablet ? 10 : 14,
                          left: isTablet ? 10 : 14,
                          child: _buildDigitalTwinStatusPill(isDark, isMobile: false),
                        ),
                        Positioned(
                          top: isTablet ? 10 : 14,
                          right: isTablet ? 10 : 14,
                          child: _buildCameraControlBar(isDark, isMobile: false),
                        ),
                        Positioned(
                          top: isTablet ? 78 : 84,
                          left: isTablet ? 10 : 14,
                          right: isTablet ? 10 : 14,
                          child: _buildWaypointChipsStrip(isDark, isMobile: false),
                        ),
                      ],

                      // Bottom HUD
                      if (isMobile) ...[
                        Positioned(
                          bottom: 10,
                          left: 10,
                          right: 10,
                          child: Column(
                            mainAxisSize: MainAxisSize.min,
                            children: [
                              if (_selectedStop != null)
                                _buildWaypointInspectorCard(_selectedStop!, isDark, isMobile: true)
                              else if (_isVehicleSelected)
                                _buildVehicleInspectorCard(isDark, isMobile: true),
                              const SizedBox(height: 6),
                              _buildTelemetryGauges(isDark, isMobile: true),
                            ],
                          ),
                        ),
                      ] else ...[
                        // Desktop & Tablet Bottom HUD
                        Positioned(
                          bottom: 14,
                          left: 14,
                          child: _buildTelemetryGauges(isDark, isMobile: false),
                        ),
                        if (_selectedStop != null)
                          Positioned(
                            bottom: 14,
                            right: 14,
                            child: _buildWaypointInspectorCard(_selectedStop!, isDark, isMobile: false),
                          )
                        else if (_isVehicleSelected)
                          Positioned(
                            bottom: 14,
                            right: 14,
                            child: _buildVehicleInspectorCard(isDark, isMobile: false),
                          ),
                      ],
                    ],
                  ),
                ),
              );
            },
          );
        }

  Widget _buildDigitalTwinStatusPill(bool isDark, {bool isMobile = false}) {
    final statusColor = _isTwinEnabled ? AppColors.success : AppColors.warning;

    return Container(
      padding: EdgeInsets.symmetric(horizontal: isMobile ? 10 : 14, vertical: isMobile ? 6 : 8),
      decoration: BoxDecoration(
        color: (isDark ? const Color(0xFF0C121F) : Colors.white).withValues(alpha: 0.94),
        borderRadius: BorderRadius.circular(10),
        border: Border.all(color: isDark ? const Color(0xFF1E293B) : const Color(0xFFCBD5E1)),
        boxShadow: const [
          BoxShadow(color: Colors.black26, blurRadius: 8, offset: Offset(0, 3)),
        ],
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        mainAxisSize: MainAxisSize.min,
        children: [
          Row(
            mainAxisSize: MainAxisSize.min,
            children: [
              Container(
                width: 9,
                height: 9,
                decoration: BoxDecoration(
                  color: statusColor,
                  shape: BoxShape.circle,
                  boxShadow: [
                    BoxShadow(color: statusColor.withValues(alpha: 0.6), blurRadius: 6),
                  ],
                ),
              ),
              const SizedBox(width: 8),
              Flexible(
                child: Text(
                  _isTwinEnabled
                      ? (isMobile ? 'TWIN: ACTIVE' : 'DIGITAL TWIN: ACTIVE (SP 3D CORRIDOR)')
                      : (isMobile ? 'TWIN: OFF' : 'DIGITAL TWIN: STANDBY (NORMAL MODE)'),
                  overflow: TextOverflow.ellipsis,
                  style: AppTypography.caption.copyWith(
                    fontWeight: FontWeight.bold,
                    letterSpacing: isMobile ? 0.4 : 0.8,
                    color: isDark ? Colors.white : Colors.black87,
                    fontSize: isMobile ? 10 : 11,
                  ),
                ),
              ),
              if (!isMobile) ...[
                const SizedBox(width: 10),
                InkWell(
                  onTap: _toggleTwinMasterSwitch,
                  borderRadius: BorderRadius.circular(6),
                  child: Container(
                    padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
                    decoration: BoxDecoration(
                      color: _isTwinEnabled ? AppColors.warning.withValues(alpha: 0.15) : AppColors.success.withValues(alpha: 0.15),
                      borderRadius: BorderRadius.circular(6),
                      border: Border.all(color: _isTwinEnabled ? AppColors.warning : AppColors.success),
                    ),
                    child: Text(
                      _isTwinEnabled ? 'PAUSE TWIN' : 'RESUME TWIN',
                      style: TextStyle(
                        fontSize: 9,
                        fontWeight: FontWeight.bold,
                        color: _isTwinEnabled ? AppColors.warning : AppColors.success,
                      ),
                    ),
                  ),
                ),
              ],
            ],
          ),
          if (!isMobile) ...[
            const SizedBox(height: 4),
            Row(
              mainAxisSize: MainAxisSize.min,
              children: [
                Text(
                  'Microservice: ${_isTwinConnected ? "Connected (Port 5050)" : "Local Engine (Autonomous)"}',
                  style: AppTypography.caption.copyWith(fontSize: 10, color: AppColors.textMuted),
                ),
                const SizedBox(width: 10),
                Text(
                  '• Packets: $_twinPacketsCount',
                  style: AppTypography.caption.copyWith(fontSize: 10, color: AppColors.primaryHover),
                ),
                const SizedBox(width: 10),
                InkWell(
                  onTap: _seedStockBurst,
                  child: Text(
                    '+ Seed Stock',
                    style: AppTypography.caption.copyWith(
                      fontSize: 10,
                      fontWeight: FontWeight.bold,
                      color: AppColors.success,
                      decoration: TextDecoration.underline,
                    ),
                  ),
                ),
              ],
            ),
          ],
        ],
      ),
    );
  }

  Widget _buildCameraControlBar(bool isDark, {bool isMobile = false}) {
    return Container(
      padding: EdgeInsets.symmetric(horizontal: isMobile ? 4 : 8, vertical: isMobile ? 4 : 6),
      decoration: BoxDecoration(
        color: (isDark ? const Color(0xFF0C121F) : Colors.white).withValues(alpha: 0.94),
        borderRadius: BorderRadius.circular(10),
        border: Border.all(color: isDark ? const Color(0xFF1E293B) : const Color(0xFFCBD5E1)),
        boxShadow: const [
          BoxShadow(color: Colors.black26, blurRadius: 6, offset: Offset(0, 2)),
        ],
      ),
      child: Row(
        mainAxisSize: MainAxisSize.min,
        children: [
          _buildToolButton(
            icon: _isPanMode ? Icons.pan_tool : Icons.threed_rotation,
            tooltip: _isPanMode ? 'Pan Mode (Active) • Click to Orbit' : 'Orbit Mode (Active) • Click to Pan',
            isActive: _isPanMode,
            onPressed: () => setState(() => _isPanMode = !_isPanMode),
          ),
          const SizedBox(width: 2),
          _buildToolButton(
            icon: _autoOrbit ? Icons.pause_circle_filled : Icons.rotate_right,
            tooltip: _autoOrbit ? 'Stop 360° Orbit' : 'Auto-Orbit 360°',
            isActive: _autoOrbit,
            onPressed: () => setState(() => _autoOrbit = !_autoOrbit),
          ),
          const SizedBox(width: 2),
          _buildToolButton(
            icon: Icons.flight_takeoff,
            tooltip: 'Toggle +120m Drone Flight Paths',
            isActive: _showAerialDrones,
            onPressed: () => setState(() => _showAerialDrones = !_showAerialDrones),
          ),
          const SizedBox(width: 2),
          _buildToolButton(
            icon: Icons.domain,
            tooltip: 'Toggle São Paulo Landmarks',
            isActive: _showBuildingLabels,
            onPressed: () => setState(() => _showBuildingLabels = !_showBuildingLabels),
          ),
          if (!isMobile) ...[
            const SizedBox(width: 2),
            _buildToolButton(
              icon: Icons.layers,
              tooltip: 'Toggle Waypoints Quick Strip',
              isActive: _isChipsStripVisible,
              onPressed: () => setState(() => _isChipsStripVisible = !_isChipsStripVisible),
            ),
            const SizedBox(width: 2),
            _buildToolButton(
              icon: Icons.zoom_in,
              tooltip: 'Zoom In',
              onPressed: () => setState(() => _zoom = (_zoom * 1.15).clamp(0.5, 3.2)),
            ),
            const SizedBox(width: 2),
            _buildToolButton(
              icon: Icons.zoom_out,
              tooltip: 'Zoom Out',
              onPressed: () => setState(() => _zoom = (_zoom / 1.15).clamp(0.5, 3.2)),
            ),
          ],
          const SizedBox(width: 2),
          _buildToolButton(
            icon: Icons.restart_alt,
            tooltip: 'Reset Perspective',
            onPressed: () => setState(() {
              _pitch = 52.0 * (math.pi / 180.0);
              _yaw = -35.0 * (math.pi / 180.0);
              _zoom = 1.0;
              _panOffset = Offset.zero;
              _isPanMode = false;
            }),
          ),
        ],
      ),
    );
  }

  Widget _buildCarrierPill(
    String carrierName,
    String shortLabel,
    Color color,
    IconData icon,
    bool isDark,
  ) {
    final isSelected = _activeCarrierName.toLowerCase().contains(
          carrierName.toLowerCase().contains('total')
              ? 'total'
              : (carrierName.toLowerCase().contains('sequoia') ? 'sequoia' : 'loggi'),
        );

    return Padding(
      padding: const EdgeInsets.only(right: 6),
      child: InkWell(
        onTap: () => _selectCarrier(carrierName),
        borderRadius: BorderRadius.circular(6),
        child: Container(
          padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
          decoration: BoxDecoration(
            color: isSelected
                ? color
                : (isDark ? const Color(0xFF0F172A) : Colors.white).withValues(alpha: 0.92),
            borderRadius: BorderRadius.circular(6),
            border: Border.all(
              color: isSelected
                  ? Colors.transparent
                  : (isDark ? color.withValues(alpha: 0.4) : color.withValues(alpha: 0.6)),
              width: isSelected ? 1.5 : 1.0,
            ),
            boxShadow: isSelected
                ? [
                    BoxShadow(color: color.withValues(alpha: 0.4), blurRadius: 6, offset: const Offset(0, 2)),
                  ]
                : null,
          ),
          child: Row(
            mainAxisSize: MainAxisSize.min,
            children: [
              Icon(
                icon,
                size: 13,
                color: isSelected ? Colors.white : color,
              ),
              const SizedBox(width: 5),
              Text(
                shortLabel,
                style: TextStyle(
                  fontSize: 10,
                  fontWeight: isSelected ? FontWeight.bold : FontWeight.w600,
                  color: isSelected ? Colors.white : (isDark ? Colors.white : Colors.black87),
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }

  Widget _buildWaypointChipsStrip(bool isDark, {bool isMobile = false}) {
    if (!_isChipsStripVisible && !isMobile) return const SizedBox.shrink();

    return Container(
      height: 32,
      padding: const EdgeInsets.symmetric(horizontal: 4),
      child: ListView(
        scrollDirection: Axis.horizontal,
        children: [
          // 1. Multi-Shipper / Carrier Selector Pills
          _buildCarrierPill('Loggi Express Direct', 'Loggi', const Color(0xFFEF4444), Icons.local_shipping, isDark),
          _buildCarrierPill('Total Express SP Priority', 'Total Express', const Color(0xFF3B82F6), Icons.local_shipping, isDark),
          _buildCarrierPill('Sequoia Cargo Intermodal', 'Sequoia', const Color(0xFF10B981), Icons.local_shipping, isDark),
          Container(
            height: 18,
            width: 1,
            margin: const EdgeInsets.symmetric(horizontal: 6, vertical: 6),
            color: isDark ? const Color(0xFF334155) : const Color(0xFFCBD5E1),
          ),
          ..._stops.map((s) {
            final isSelected = _selectedStop?.code == s.code;
            return Padding(
              padding: const EdgeInsets.only(right: 6),
              child: InkWell(
                onTap: () {
                  setState(() {
                    _selectedStop = s;
                    _selectedBuilding = null;
                    _isVehicleSelected = false;
                  });
                },
                borderRadius: BorderRadius.circular(6),
                child: Container(
                  padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 4),
                  decoration: BoxDecoration(
                    color: isSelected
                        ? (s.isHub ? const Color(0xFF6366F1) : const Color(0xFF10B981))
                        : (isDark ? const Color(0xFF0F172A) : Colors.white).withValues(alpha: 0.92),
                    borderRadius: BorderRadius.circular(6),
                    border: Border.all(
                      color: isSelected
                          ? Colors.transparent
                          : (isDark ? const Color(0xFF334155) : const Color(0xFFCBD5E1)),
                    ),
                  ),
                  child: Row(
                    mainAxisSize: MainAxisSize.min,
                    children: [
                      Icon(
                        s.isHub ? Icons.warehouse : Icons.location_on,
                        size: 13,
                        color: isSelected ? Colors.white : (s.isHub ? const Color(0xFF6366F1) : const Color(0xFF10B981)),
                      ),
                      const SizedBox(width: 4),
                      Text(
                        s.code,
                        style: TextStyle(
                          fontSize: 10,
                          fontWeight: isSelected ? FontWeight.bold : FontWeight.w500,
                          color: isSelected ? Colors.white : (isDark ? Colors.white : Colors.black87),
                        ),
                      ),
                    ],
                  ),
                ),
              ),
            );
          }),
          Padding(
            padding: const EdgeInsets.only(right: 6),
            child: InkWell(
              onTap: () {
                setState(() {
                  _isVehicleSelected = true;
                  _selectedStop = null;
                  _selectedBuilding = null;
                });
              },
              borderRadius: BorderRadius.circular(6),
              child: Container(
                padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 4),
                decoration: BoxDecoration(
                  color: _isVehicleSelected
                      ? _activeVehicleColor
                      : (isDark ? const Color(0xFF0F172A) : Colors.white).withValues(alpha: 0.92),
                  borderRadius: BorderRadius.circular(6),
                  border: Border.all(
                    color: _isVehicleSelected
                        ? Colors.transparent
                        : (isDark ? const Color(0xFF334155) : const Color(0xFFCBD5E1)),
                  ),
                ),
                child: Row(
                  mainAxisSize: MainAxisSize.min,
                  children: [
                    Icon(
                      Icons.local_shipping,
                      size: 13,
                      color: _isVehicleSelected ? Colors.white : _activeVehicleColor,
                    ),
                    const SizedBox(width: 4),
                    Text(
                      _activeVehicleBadge.contains('FLEET') ? 'Van #01' : _activeVehicleBadge,
                      style: TextStyle(
                        fontSize: 10,
                        fontWeight: _isVehicleSelected ? FontWeight.bold : FontWeight.w500,
                        color: _isVehicleSelected ? Colors.white : (isDark ? Colors.white : Colors.black87),
                      ),
                    ),
                  ],
                ),
              ),
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildToolButton({
    required IconData icon,
    required String tooltip,
    required VoidCallback onPressed,
    bool isActive = false,
  }) {
    return IconButton(
      icon: Icon(icon, size: 16),
      tooltip: tooltip,
      visualDensity: VisualDensity.compact,
      color: isActive ? AppColors.primary : AppColors.textSecondary,
      style: IconButton.styleFrom(
        backgroundColor: isActive ? AppColors.primary.withValues(alpha: 0.15) : Colors.transparent,
        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(6)),
      ),
      onPressed: onPressed,
    );
  }

  Widget _buildTelemetryGauges(bool isDark, {bool isMobile = false}) {
    return Container(
      padding: EdgeInsets.all(isMobile ? 8 : 12),
      decoration: BoxDecoration(
        color: (isDark ? const Color(0xFF0C121F) : Colors.white).withValues(alpha: 0.94),
        borderRadius: BorderRadius.circular(10),
        border: Border.all(color: isDark ? const Color(0xFF1E293B) : const Color(0xFFCBD5E1)),
        boxShadow: const [
          BoxShadow(color: Colors.black26, blurRadius: 8, offset: Offset(0, 3)),
        ],
      ),
      child: isMobile
          ? SingleChildScrollView(
              scrollDirection: Axis.horizontal,
              child: Row(
                children: [
                  _buildMetricBadge('SPEED', '${_twinSpeed.toStringAsFixed(0)} km/h', AppColors.primary),
                  const SizedBox(width: 6),
                  _buildMetricBadge('HEADING', '${_twinHeading.toStringAsFixed(0)}°', AppColors.info),
                  const SizedBox(width: 6),
                  _buildMetricBadge('ALTITUDE', '${_twinAltitude.toStringAsFixed(0)} m', AppColors.success),
                  const SizedBox(width: 6),
                  _buildMetricBadge('STOCK UNITS', '$_twinInventoryUnits', AppColors.warning),
                ],
              ),
            )
          : Wrap(
              spacing: 8,
              runSpacing: 6,
              crossAxisAlignment: WrapCrossAlignment.center,
              children: [
                _buildMetricBadge('SPEED', '${_twinSpeed.toStringAsFixed(0)} km/h', AppColors.primary),
                _buildMetricBadge('HEADING', '${_twinHeading.toStringAsFixed(0)}°', AppColors.info),
                _buildMetricBadge('ALTITUDE', '${_twinAltitude.toStringAsFixed(0)} m', AppColors.success),
                _buildMetricBadge('STOCK UNITS', '$_twinInventoryUnits', AppColors.warning),
              ],
            ),
    );
  }

  Widget _buildMetricBadge(String label, String value, Color color) {
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 6),
      decoration: BoxDecoration(
        color: color.withValues(alpha: 0.12),
        borderRadius: BorderRadius.circular(6),
        border: Border.all(color: color.withValues(alpha: 0.25)),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        mainAxisSize: MainAxisSize.min,
        children: [
          Text(label, style: TextStyle(fontSize: 8, fontWeight: FontWeight.bold, color: color)),
          const SizedBox(height: 2),
          Text(value, style: const TextStyle(fontSize: 12, fontWeight: FontWeight.bold)),
        ],
      ),
    );
  }

  Widget _buildWaypointInspectorCard(Stop3D stop, bool isDark, {bool isMobile = false}) {
    return Container(
      constraints: BoxConstraints(maxWidth: isMobile ? double.infinity : 340),
      padding: const EdgeInsets.all(14),
      decoration: BoxDecoration(
        color: (isDark ? const Color(0xFF0C121F) : Colors.white).withValues(alpha: 0.96),
        borderRadius: BorderRadius.circular(12),
        border: Border.all(color: isDark ? const Color(0xFF1E293B) : const Color(0xFFCBD5E1)),
        boxShadow: const [
          BoxShadow(color: Colors.black38, blurRadius: 10, offset: Offset(0, 4)),
        ],
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        mainAxisSize: MainAxisSize.min,
        children: [
          Row(
            children: [
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 2),
                decoration: BoxDecoration(
                  color: stop.isHub ? const Color(0xFF6366F1) : AppColors.success,
                  borderRadius: BorderRadius.circular(4),
                ),
                child: Text(
                  stop.code,
                  style: const TextStyle(fontSize: 10, fontWeight: FontWeight.bold, color: Colors.white),
                ),
              ),
              const SizedBox(width: 8),
              Expanded(
                child: Text(
                  stop.title,
                  style: AppTypography.bodySmall.copyWith(fontWeight: FontWeight.bold),
                  overflow: TextOverflow.ellipsis,
                ),
              ),
              IconButton(
                icon: const Icon(Icons.close, size: 16),
                padding: EdgeInsets.zero,
                constraints: const BoxConstraints(),
                tooltip: 'Dismiss',
                onPressed: () => setState(() => _selectedStop = null),
              ),
            ],
          ),
          const SizedBox(height: 6),
          Text(
            stop.address,
            style: AppTypography.caption.copyWith(color: AppColors.textMuted, fontSize: 11),
          ),
          const SizedBox(height: 10),
          Wrap(
            alignment: WrapAlignment.spaceBetween,
            crossAxisAlignment: WrapCrossAlignment.center,
            spacing: 8,
            runSpacing: 6,
            children: [
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 2),
                decoration: BoxDecoration(
                  color: AppColors.warningBg,
                  borderRadius: BorderRadius.circular(4),
                ),
                child: Text(
                  stop.status,
                  style: TextStyle(fontSize: 9, fontWeight: FontWeight.bold, color: AppColors.warning),
                ),
              ),
              if (stop.isHub) ...[
                ElevatedButton.icon(
                  icon: const Icon(Icons.rocket_launch, size: 14),
                  label: const Text('Dispatch Drone'),
                  style: ElevatedButton.styleFrom(
                    backgroundColor: const Color(0xFF6366F1),
                    foregroundColor: Colors.white,
                    padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 6),
                    visualDensity: VisualDensity.compact,
                  ),
                  onPressed: () => _dispatchDroneFromHub(stop),
                ),
              ] else ...[
                if (widget.onHandoverRequested != null)
                  Tooltip(
                    message: _canVerifyHandover
                        ? 'Verify delivery with recipient 6-digit confirmation PIN'
                        : 'Access restricted: Only authorized Shipper or Courier can verify PIN',
                    child: ElevatedButton.icon(
                      icon: Icon(_canVerifyHandover ? Icons.verified : Icons.lock_outline, size: 14),
                      label: Text(_canVerifyHandover ? 'Handover PIN' : 'Handover (Locked)'),
                      style: ElevatedButton.styleFrom(
                        backgroundColor: _canVerifyHandover ? AppColors.success : AppColors.surfaceOverlay,
                        foregroundColor: _canVerifyHandover ? Colors.white : AppColors.textMuted,
                        padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 6),
                        visualDensity: VisualDensity.compact,
                      ),
                      onPressed: _canVerifyHandover ? () => widget.onHandoverRequested?.call() : null,
                    ),
                  ),
              ],
              TextButton.icon(
                icon: const Icon(Icons.center_focus_strong, size: 14),
                label: const Text('Focus', style: TextStyle(fontSize: 11)),
                style: TextButton.styleFrom(visualDensity: VisualDensity.compact),
                onPressed: () => _focusCameraOn(stop.x, stop.y),
              ),
            ],
          ),
        ],
      ),
    );
  }

  Widget _buildVehicleInspectorCard(bool isDark, {bool isMobile = false}) {
    return Container(
      constraints: BoxConstraints(maxWidth: isMobile ? double.infinity : 340),
      padding: const EdgeInsets.all(14),
      decoration: BoxDecoration(
        color: (isDark ? const Color(0xFF0C121F) : Colors.white).withValues(alpha: 0.96),
        borderRadius: BorderRadius.circular(12),
        border: Border.all(color: isDark ? const Color(0xFF1E293B) : const Color(0xFFCBD5E1)),
        boxShadow: const [
          BoxShadow(color: Colors.black38, blurRadius: 10, offset: Offset(0, 4)),
        ],
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        mainAxisSize: MainAxisSize.min,
        children: [
          Row(
            children: [
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 2),
                decoration: BoxDecoration(
                  color: _activeVehicleColor,
                  borderRadius: BorderRadius.circular(4),
                ),
                child: Text(
                  _activeVehicleBadge,
                  style: const TextStyle(fontSize: 10, fontWeight: FontWeight.bold, color: Colors.white),
                ),
              ),
              const SizedBox(width: 8),
              Expanded(
                child: Text(
                  _activeVehicleModel,
                  style: AppTypography.bodySmall.copyWith(fontWeight: FontWeight.bold),
                  overflow: TextOverflow.ellipsis,
                ),
              ),
              IconButton(
                icon: const Icon(Icons.close, size: 16),
                padding: EdgeInsets.zero,
                constraints: const BoxConstraints(),
                tooltip: 'Dismiss',
                onPressed: () => setState(() => _isVehicleSelected = false),
              ),
            ],
          ),
          const SizedBox(height: 6),
          Text(
            '$_activeCarrierName • Plate: $_activeVehiclePlate • Tracking: $_activeTrackingNumber',
            style: AppTypography.caption.copyWith(color: AppColors.primary, fontWeight: FontWeight.bold),
          ),
          const SizedBox(height: 4),
          Text(
            'Destination: $_activeDestinationAddress',
            style: AppTypography.caption.copyWith(color: AppColors.textMuted, fontSize: 11),
            maxLines: 2,
            overflow: TextOverflow.ellipsis,
          ),
          const SizedBox(height: 10),
          Wrap(
            alignment: WrapAlignment.spaceBetween,
            crossAxisAlignment: WrapCrossAlignment.center,
            spacing: 8,
            runSpacing: 6,
            children: [
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 2),
                decoration: BoxDecoration(
                  color: AppColors.infoBg,
                  borderRadius: BorderRadius.circular(4),
                ),
                child: Text(
                  (widget.selectedShipment?.status ?? 'IN TRANSIT (LIVE)').toUpperCase(),
                  style: const TextStyle(fontSize: 9, fontWeight: FontWeight.bold, color: AppColors.info),
                ),
              ),
              if (widget.onHandoverRequested != null)
                Tooltip(
                  message: _canVerifyHandover
                      ? 'Confirm client doorstep handover via PIN verification'
                      : 'Access restricted: Only authorized Shipper or Courier can verify PIN',
                  child: ElevatedButton.icon(
                    icon: Icon(_canVerifyHandover ? Icons.verified_user : Icons.lock_outline, size: 14),
                    label: Text(_canVerifyHandover ? 'Shipper Handover' : 'Shipper Handover (Locked)'),
                    style: ElevatedButton.styleFrom(
                      backgroundColor: _canVerifyHandover ? AppColors.success : AppColors.surfaceOverlay,
                      foregroundColor: _canVerifyHandover ? Colors.white : AppColors.textMuted,
                      padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 6),
                      visualDensity: VisualDensity.compact,
                    ),
                    onPressed: _canVerifyHandover ? () => widget.onHandoverRequested?.call() : null,
                  ),
                ),
            ],
          ),
        ],
      ),
    );
  }
}

/// Custom 3D Projection Painter
class _DigitalTwin3dPainter extends CustomPainter {
  final double pitch;
  final double yaw;
  final double zoom;
  final Offset panOffset;
  final bool isDark;
  final List<Building3D> buildings;
  final List<Stop3D> stops;
  final List<Offset> routePath;
  final Offset vehiclePos;
  final double vehicleHeading;
  final Stop3D? selectedStop;
  final Building3D? selectedBuilding;
  final Stop3D? hoveredStop;
  final bool isVehicleSelected;
  final bool isHoveringVehicle;
  final bool showAerialDrones;
  final bool showBuildingLabels;
  final int dronePhase;
  final double pulseT;
  final Color vehicleColor;
  final String vehicleLabel;

  _DigitalTwin3dPainter({
    required this.pitch,
    required this.yaw,
    required this.zoom,
    required this.panOffset,
    required this.isDark,
    required this.buildings,
    required this.stops,
    required this.routePath,
    required this.vehiclePos,
    required this.vehicleHeading,
    required this.selectedStop,
    this.selectedBuilding,
    this.hoveredStop,
    this.isVehicleSelected = false,
    this.isHoveringVehicle = false,
    required this.showAerialDrones,
    required this.showBuildingLabels,
    required this.dronePhase,
    required this.pulseT,
    this.vehicleColor = const Color(0xFFF59E0B),
    this.vehicleLabel = 'VAN #01',
  });

  /// Mathematical 3D Coordinate Projection: (worldX, worldY, altitudeZ) -> (screenU, screenV)
  Offset _project(double wx, double wy, double wz, Size size) {
    final cx = size.width / 2 + panOffset.dx;
    final cy = size.height / 2 + panOffset.dy;
    final scale = math.min(size.width, size.height) * 0.52 * zoom;

    // 1. Yaw rotation around Z axis
    final cosYaw = math.cos(yaw);
    final sinYaw = math.sin(yaw);
    final rotX = wx * cosYaw - wy * sinYaw;
    final rotY = wx * sinYaw + wy * cosYaw;

    // 2. Pitch rotation around X axis
    final cosPitch = math.cos(pitch);
    final sinPitch = math.sin(pitch);

    // Projected 2D screen coordinates with isometric tilt
    final screenX = cx + rotX * scale;
    final screenY = cy + (rotY * cosPitch * scale) - (wz * sinPitch * 0.45 * zoom);

    return Offset(screenX, screenY);
  }

  @override
  void paint(Canvas canvas, Size size) {
    _draw3dGrid(canvas, size);
    _draw3dRoadNetwork(canvas, size);
    _draw3dBuildings(canvas, size);
    _draw3dWaypoints(canvas, size);
    _draw3dCourierVehicle(canvas, size);
    if (showAerialDrones) {
      _draw3dAerialDroneCorridor(canvas, size);
    }
  }

  void _draw3dGrid(Canvas canvas, Size size) {
    final gridPaint = Paint()
      ..color = isDark ? const Color(0xFF131D30).withValues(alpha: 0.5) : const Color(0xFFCBD5E1).withValues(alpha: 0.6)
      ..strokeWidth = 1.0;

    const steps = 14;
    for (int i = -steps; i <= steps; i++) {
      final t = i / steps;
      final p1 = _project(-1.2, t * 1.2, 0, size);
      final p2 = _project(1.2, t * 1.2, 0, size);
      canvas.drawLine(p1, p2, gridPaint);

      final p3 = _project(t * 1.2, -1.2, 0, size);
      final p4 = _project(t * 1.2, 1.2, 0, size);
      canvas.drawLine(p3, p4, gridPaint);
    }
  }

  void _draw3dRoadNetwork(Canvas canvas, Size size) {
    if (routePath.length < 2) return;

    // Outer Glow / Road Bed
    final roadBedPaint = Paint()
      ..color = isDark ? const Color(0xFF1E293B) : const Color(0xFFCBD5E1)
      ..strokeWidth = 14.0 * zoom
      ..strokeCap = StrokeCap.round
      ..strokeJoin = StrokeJoin.round;

    final roadConduitPaint = Paint()
      ..color = const Color(0xFF6366F1).withValues(alpha: isDark ? 0.85 : 0.7)
      ..strokeWidth = 5.0 * zoom
      ..strokeCap = StrokeCap.round;

    final path = Path();
    for (int i = 0; i < routePath.length; i++) {
      final p = _project(routePath[i].dx, routePath[i].dy, 0, size);
      if (i == 0) {
        path.moveTo(p.dx, p.dy);
      } else {
        path.lineTo(p.dx, p.dy);
      }
    }

    canvas.drawPath(path, roadBedPaint);
    canvas.drawPath(path, roadConduitPaint);

    // Inter-Hub Freight Corridors (CD-01 Mooca linking to regional facilities)
    final hubCorridorPaint = Paint()
      ..color = const Color(0xFF06B6D4).withValues(alpha: isDark ? 0.45 : 0.4)
      ..strokeWidth = 2.5 * zoom
      ..style = PaintingStyle.stroke;

    final cd01Pos = _project(-0.75, -0.65, 0, size);
    final otherHubs = const [
      Offset(-0.85, 0.45), // CD-02 Campinas
      Offset(0.20, -0.80), // CD-03 Guarulhos
      Offset(-0.45, 0.75), // XD-01 SBC
      Offset(0.75, -0.25), // XD-02 Osasco
    ];

    for (final hubTarget in otherHubs) {
      final hPos = _project(hubTarget.dx, hubTarget.dy, 0, size);
      canvas.drawLine(cd01Pos, hPos, hubCorridorPaint);
    }
  }

  void _draw3dBuildings(Canvas canvas, Size size) {
    for (final b in buildings) {
      final hw = b.width / 2;
      final hd = b.depth / 2;

      // Base footprint (4 points at z=0)
      final b1 = _project(b.x - hw, b.y - hd, 0, size);
      final b2 = _project(b.x + hw, b.y - hd, 0, size);
      final b3 = _project(b.x + hw, b.y + hd, 0, size);
      final b4 = _project(b.x - hw, b.y + hd, 0, size);

      // Roof footprint (4 points at z=height)
      final r1 = _project(b.x - hw, b.y - hd, b.height, size);
      final r2 = _project(b.x + hw, b.y - hd, b.height, size);
      final r3 = _project(b.x + hw, b.y + hd, b.height, size);
      final r4 = _project(b.x - hw, b.y + hd, b.height, size);

      // Wall Shading Paints
      final wallShade1 = Paint()
        ..color = (isDark ? b.color.withValues(alpha: 0.35) : b.color.withValues(alpha: 0.45));
      final wallShade2 = Paint()
        ..color = (isDark ? b.color.withValues(alpha: 0.25) : b.color.withValues(alpha: 0.35));
      final roofPaint = Paint()
        ..color = (isDark ? b.color.withValues(alpha: 0.65) : b.color.withValues(alpha: 0.8));
      final edgePaint = Paint()
        ..color = b.color.withValues(alpha: 0.9)
        ..style = PaintingStyle.stroke
        ..strokeWidth = 1.2;

      // Front Face
      final wall1 = Path()..moveTo(b1.dx, b1.dy)..lineTo(b2.dx, b2.dy)..lineTo(r2.dx, r2.dy)..lineTo(r1.dx, r1.dy)..close();
      canvas.drawPath(wall1, wallShade1);
      canvas.drawPath(wall1, edgePaint);

      // Side Face 1
      final wall2 = Path()..moveTo(b2.dx, b2.dy)..lineTo(b3.dx, b3.dy)..lineTo(r3.dx, r3.dy)..lineTo(r2.dx, r2.dy)..close();
      canvas.drawPath(wall2, wallShade2);
      canvas.drawPath(wall2, edgePaint);

      // Side Face 2
      final wall3 = Path()..moveTo(b4.dx, b4.dy)..lineTo(b1.dx, b1.dy)..lineTo(r1.dx, r1.dy)..lineTo(r4.dx, r4.dy)..close();
      canvas.drawPath(wall3, wallShade2);
      canvas.drawPath(wall3, edgePaint);

      // Roof Face
      final roof = Path()..moveTo(r1.dx, r1.dy)..lineTo(r2.dx, r2.dy)..lineTo(r3.dx, r3.dy)..lineTo(r4.dx, r4.dy)..close();
      canvas.drawPath(roof, roofPaint);
      canvas.drawPath(roof, edgePaint);

      // Landmark Label
      if (showBuildingLabels) {
        final tp = TextPainter(
          text: TextSpan(
            text: b.name,
            style: TextStyle(
              fontSize: 10,
              fontWeight: FontWeight.bold,
              color: isDark ? const Color(0xFFF1F5F9) : const Color(0xFF0F172A),
            ),
          ),
          textDirection: TextDirection.ltr,
        )..layout();

        final badgeRect = RRect.fromRectAndRadius(
          Rect.fromCenter(
            center: Offset(r1.dx, r1.dy - 12),
            width: tp.width + 12,
            height: tp.height + 6,
          ),
          const Radius.circular(5),
        );
        final badgePaint = Paint()
          ..color = (isDark ? const Color(0xFF0C121F) : Colors.white).withValues(alpha: 0.94);
        final badgeBorder = Paint()
          ..color = isDark ? const Color(0xFF334155) : const Color(0xFFCBD5E1)
          ..style = PaintingStyle.stroke
          ..strokeWidth = 1.0;

        canvas.drawRRect(badgeRect, badgePaint);
        canvas.drawRRect(badgeRect, badgeBorder);
        tp.paint(canvas, Offset(r1.dx - tp.width / 2, r1.dy - 12 - tp.height / 2));
      }
    }
  }

  void _draw3dWaypoints(Canvas canvas, Size size) {
    for (final s in stops) {
      final base = _project(s.x, s.y, 0, size);
      final top = _project(s.x, s.y, 80.0, size);

      final isSelected = selectedStop?.code == s.code;
      final isHovered = hoveredStop?.code == s.code;
      final beaconColor = s.isHub ? const Color(0xFF6366F1) : const Color(0xFF10B981);

      // Holographic Light Beam (Cylinder from ground up)
      final beamPaint = Paint()
        ..shader = LinearGradient(
          begin: Alignment.bottomCenter,
          end: Alignment.topCenter,
          colors: [
            beaconColor.withValues(alpha: isSelected ? 0.85 : (isHovered ? 0.6 : 0.4)),
            beaconColor.withValues(alpha: 0.0),
          ],
        ).createShader(Rect.fromPoints(base, top))
        ..strokeWidth = (isSelected ? 14.0 : (isHovered ? 9.0 : 6.0)) * zoom
        ..strokeCap = StrokeCap.round;

      canvas.drawLine(base, top, beamPaint);

      // Ground Pulsing Ring
      final ringRadius = (12.0 + pulseT * (isSelected ? 22.0 : 14.0)) * zoom;
      final ringPaint = Paint()
        ..color = beaconColor.withValues(alpha: (1.0 - pulseT).clamp(0.0, isSelected ? 0.95 : 0.8))
        ..style = PaintingStyle.stroke
        ..strokeWidth = isSelected ? 3.0 : 2.0;
      canvas.drawCircle(base, ringRadius, ringPaint);

      // Floating Waypoint Beacon Sphere
      final spherePaint = Paint()..color = beaconColor;
      canvas.drawCircle(top, (isSelected ? 8.5 : (isHovered ? 6.5 : 5.0)) * zoom, spherePaint);

      // Interactive Reticle on Selected Object
      if (isSelected) {
        final reticlePaint = Paint()
          ..color = (isDark ? Colors.cyanAccent : const Color(0xFF0284C7))
          ..style = PaintingStyle.stroke
          ..strokeWidth = 1.8;
        final reticleRadius = 16.0 * zoom;
        canvas.drawCircle(top, reticleRadius, reticlePaint);
        // Crosshair tick marks
        canvas.drawLine(Offset(top.dx - reticleRadius - 5, top.dy), Offset(top.dx - reticleRadius + 2, top.dy), reticlePaint);
        canvas.drawLine(Offset(top.dx + reticleRadius - 2, top.dy), Offset(top.dx + reticleRadius + 5, top.dy), reticlePaint);
        canvas.drawLine(Offset(top.dx, top.dy - reticleRadius - 5), Offset(top.dx, top.dy - reticleRadius + 2), reticlePaint);
        canvas.drawLine(Offset(top.dx, top.dy + reticleRadius - 2), Offset(top.dx, top.dy + reticleRadius + 5), reticlePaint);
      }
    }
  }

  void _draw3dCourierVehicle(Canvas canvas, Size size) {
    final vPos = _project(vehiclePos.dx, vehiclePos.dy, 8.0, size);
    final groundPos = _project(vehiclePos.dx, vehiclePos.dy, 0.0, size);

    // Vehicle Shadow on Ground
    final shadowPaint = Paint()..color = Colors.black.withValues(alpha: 0.4);
    canvas.drawOval(
      Rect.fromCenter(center: groundPos, width: 26 * zoom, height: 16 * zoom),
      shadowPaint,
    );

    // Interactive Selection / Hover Glow for Courier Vehicle
    if (isVehicleSelected || isHoveringVehicle) {
      final selectRingPaint = Paint()
        ..color = vehicleColor
        ..style = PaintingStyle.stroke
        ..strokeWidth = isVehicleSelected ? 2.5 : 1.5;
      canvas.drawCircle(groundPos, (24.0 + pulseT * 8.0) * zoom, selectRingPaint);

      if (isVehicleSelected) {
        final tp = TextPainter(
          text: TextSpan(
            text: '$vehicleLabel [TRACKED]',
            style: TextStyle(fontSize: 8, fontWeight: FontWeight.bold, color: vehicleColor),
          ),
          textDirection: TextDirection.ltr,
        )..layout();

        final badgeRect = RRect.fromRectAndRadius(
          Rect.fromCenter(
            center: Offset(vPos.dx, vPos.dy - 18),
            width: tp.width + 8,
            height: tp.height + 4,
          ),
          const Radius.circular(4),
        );
        canvas.drawRRect(badgeRect, Paint()..color = (isDark ? const Color(0xFF0C121F) : Colors.white).withValues(alpha: 0.95));
        canvas.drawRRect(badgeRect, Paint()..color = vehicleColor..style = PaintingStyle.stroke..strokeWidth = 1.0);
        tp.paint(canvas, Offset(vPos.dx - tp.width / 2, vPos.dy - 18 - tp.height / 2));
      }
    }

    // 3D Vehicle Cabin (Sprinter Van Body)
    final vanPaint = Paint()..color = vehicleColor;
    final windshieldPaint = Paint()..color = const Color(0xFF38BDF8);

    canvas.drawRRect(
      RRect.fromRectAndRadius(
        Rect.fromCenter(center: vPos, width: 22 * zoom, height: 14 * zoom),
        const Radius.circular(4),
      ),
      vanPaint,
    );

    // Front Windshield
    canvas.drawCircle(Offset(vPos.dx + 4 * zoom, vPos.dy), 3 * zoom, windshieldPaint);

    // Forward Headlight Cone Illuminating Asphalt
    final headlightPaint = Paint()
      ..shader = RadialGradient(
        colors: [
          Colors.amber.withValues(alpha: 0.5),
          Colors.amber.withValues(alpha: 0.0),
        ],
      ).createShader(Rect.fromCircle(center: groundPos, radius: 45 * zoom));

    final headlightCone = Path()
      ..moveTo(groundPos.dx, groundPos.dy)
      ..lineTo(groundPos.dx + 40 * zoom, groundPos.dy - 20 * zoom)
      ..lineTo(groundPos.dx + 40 * zoom, groundPos.dy + 20 * zoom)
      ..close();
    canvas.drawPath(headlightCone, headlightPaint);
  }

  void _draw3dAerialDroneCorridor(Canvas canvas, Size size) {
    // Aerial Drone Path at +120m Altitude connecting CD-01 to Berrini WTC
    final droneStart = _project(-0.75, -0.65, 120.0, size);
    final droneEnd = _project(0.75, 0.70, 120.0, size);

    final droneLinePaint = Paint()
      ..color = (isDark ? const Color(0xFF06B6D4) : const Color(0xFF0284C7)).withValues(alpha: isDark ? 0.4 : 0.6)
      ..strokeWidth = 2.0
      ..style = PaintingStyle.stroke;
    canvas.drawLine(droneStart, droneEnd, droneLinePaint);

    // Drone Position
    final dt = (dronePhase % 180) / 180.0;
    final droneScreenPos = Offset(
      droneStart.dx + (droneEnd.dx - droneStart.dx) * dt,
      droneStart.dy + (droneEnd.dy - droneStart.dy) * dt,
    );

    // Drone Quadcopter Icon & Rotors
    final droneBodyPaint = Paint()..color = isDark ? const Color(0xFF06B6D4) : const Color(0xFF0284C7);
    canvas.drawCircle(droneScreenPos, 6.0 * zoom, droneBodyPaint);

    // Rotor Circles
    final rotorPaint = Paint()
      ..color = (isDark ? Colors.cyanAccent : const Color(0xFF0369A1)).withValues(alpha: 0.8)
      ..style = PaintingStyle.stroke
      ..strokeWidth = 1.2;
    canvas.drawCircle(Offset(droneScreenPos.dx - 8, droneScreenPos.dy), 3.5, rotorPaint);
    canvas.drawCircle(Offset(droneScreenPos.dx + 8, droneScreenPos.dy), 3.5, rotorPaint);

    // Altitude Badge with pill background for crystal clarity
    final tp = TextPainter(
      text: TextSpan(
        text: 'AERO-DRONE 01 [+120m]',
        style: TextStyle(
          fontSize: 8,
          fontWeight: FontWeight.bold,
          color: isDark ? Colors.cyanAccent : const Color(0xFF0E7490),
        ),
      ),
      textDirection: TextDirection.ltr,
    )..layout();

    final badgeRect = RRect.fromRectAndRadius(
      Rect.fromCenter(
        center: Offset(droneScreenPos.dx, droneScreenPos.dy - 16 + tp.height / 2),
        width: tp.width + 8,
        height: tp.height + 4,
      ),
      const Radius.circular(4),
    );
    canvas.drawRRect(
      badgeRect,
      Paint()..color = (isDark ? const Color(0xFF0C121F) : Colors.white).withValues(alpha: 0.94),
    );
    canvas.drawRRect(
      badgeRect,
      Paint()
        ..color = (isDark ? const Color(0xFF06B6D4) : const Color(0xFFCBD5E1))
        ..style = PaintingStyle.stroke
        ..strokeWidth = 0.8,
    );
    tp.paint(canvas, Offset(droneScreenPos.dx - tp.width / 2, droneScreenPos.dy - 16));
  }

  @override
  bool shouldRepaint(covariant _DigitalTwin3dPainter oldDelegate) => true;
}
