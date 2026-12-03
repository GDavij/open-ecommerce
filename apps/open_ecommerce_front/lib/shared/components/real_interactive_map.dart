import 'dart:async';
import 'package:flutter/material.dart';
import 'package:flutter_map/flutter_map.dart';
import 'package:latlong2/latlong.dart';
import '../../core/auth/permission_service.dart';
import '../../core/models/shipment_model.dart';
import '../../core/theme/app_colors.dart';
import '../../core/theme/app_typography.dart';

class RealMapStop {
  final int order;
  final String title;
  final String streetAddress;
  final String recipient;
  final String trackingCode;
  String status;
  final LatLng point;
  final bool isHub;
  String eta;

  RealMapStop({
    required this.order,
    required this.title,
    required this.streetAddress,
    required this.recipient,
    required this.trackingCode,
    required this.status,
    required this.point,
    this.isHub = false,
    required this.eta,
  });
}

class EnterpriseHubMapItem {
  final String code;
  final String name;
  final String type;
  final String city;
  final LatLng point;
  final double coverageRadiusMeters;
  final int capacityUnits;
  final int currentInventoryUnits;
  final int activeDocks;
  final int totalDocks;
  final int fleetCount;
  final Color color;

  const EnterpriseHubMapItem({
    required this.code,
    required this.name,
    required this.type,
    required this.city,
    required this.point,
    required this.coverageRadiusMeters,
    required this.capacityUnits,
    required this.currentInventoryUnits,
    required this.activeDocks,
    required this.totalDocks,
    required this.fleetCount,
    required this.color,
  });

  double get utilizationPercentage => capacityUnits > 0 ? (currentInventoryUnits / capacityUnits * 100.0) : 0.0;
}

class RealInteractiveMap extends StatefulWidget {
  final ShipmentModel? selectedShipment;
  final List<ShipmentModel>? allShipments;
  final ValueChanged<RealMapStop>? onStopSelected;

  const RealInteractiveMap({
    super.key,
    this.selectedShipment,
    this.allShipments,
    this.onStopSelected,
  });

  @override
  State<RealInteractiveMap> createState() => _RealInteractiveMapState();
}

class _RealInteractiveMapState extends State<RealInteractiveMap> {
  final MapController _mapController = MapController();
  final TextEditingController _searchController = TextEditingController();

  RealMapStop? _selectedStop;
  EnterpriseHubMapItem? _selectedHub;
  bool? _mapDarkOverride;
  bool _showTrafficLayer = false;
  bool _showEnterpriseHubs = true;
  bool _isSimulating = false;
  Timer? _simulationTimer;
  int _simulationStep = 0;

  double _courierSpeed = 42.0;
  double _courierHeading = 52.0;

  static final List<EnterpriseHubMapItem> _enterpriseHubs = [
    const EnterpriseHubMapItem(
      code: 'CD-01-SP',
      name: 'Centro de Distribuição Mega-Hub Mooca/Brás',
      type: 'DistributionCenter',
      city: 'São Paulo',
      point: LatLng(-23.5489, -46.6125),
      coverageRadiusMeters: 35000,
      capacityUnits: 50000,
      currentInventoryUnits: 34200,
      activeDocks: 18,
      totalDocks: 24,
      fleetCount: 42,
      color: Color(0xFF6366F1),
    ),
    const EnterpriseHubMapItem(
      code: 'CD-02-CPS',
      name: 'CD Regional Intermodal Campinas',
      type: 'DistributionCenter',
      city: 'Campinas',
      point: LatLng(-22.9099, -47.0626),
      coverageRadiusMeters: 60000,
      capacityUnits: 38000,
      currentInventoryUnits: 26400,
      activeDocks: 14,
      totalDocks: 18,
      fleetCount: 28,
      color: Color(0xFF3B82F6),
    ),
    const EnterpriseHubMapItem(
      code: 'CD-03-GRU',
      name: 'Terminal Aéreo & Carga Expressa Guarulhos',
      type: 'AirCargoHub',
      city: 'Guarulhos',
      point: LatLng(-23.4356, -46.4731),
      coverageRadiusMeters: 45000,
      capacityUnits: 25000,
      currentInventoryUnits: 18900,
      activeDocks: 12,
      totalDocks: 16,
      fleetCount: 22,
      color: Color(0xFF06B6D4),
    ),
    const EnterpriseHubMapItem(
      code: 'XD-01-SBC',
      name: 'Cross-Docking ABC Paulista (Anchieta)',
      type: 'CrossDocking',
      city: 'São Bernardo do Campo',
      point: LatLng(-23.6944, -46.5654),
      coverageRadiusMeters: 25000,
      capacityUnits: 15000,
      currentInventoryUnits: 7200,
      activeDocks: 11,
      totalDocks: 14,
      fleetCount: 16,
      color: Color(0xFF10B981),
    ),
    const EnterpriseHubMapItem(
      code: 'XD-02-OSA',
      name: 'Centro Operacional Oeste (Castello Branco / Osasco)',
      type: 'CrossDocking',
      city: 'Osasco',
      point: LatLng(-23.5329, -46.7920),
      coverageRadiusMeters: 30000,
      capacityUnits: 20000,
      currentInventoryUnits: 12400,
      activeDocks: 12,
      totalDocks: 16,
      fleetCount: 20,
      color: Color(0xFFF59E0B),
    ),
  ];

  static final List<List<LatLng>> _interHubCorridors = [
    // CD-01 Mooca to CD-03 Guarulhos
    [const LatLng(-23.5489, -46.6125), const LatLng(-23.4800, -46.5400), const LatLng(-23.4356, -46.4731)],
    // CD-01 Mooca to CD-02 Campinas
    [const LatLng(-23.5489, -46.6125), const LatLng(-23.3500, -46.8500), const LatLng(-23.1000, -46.9500), const LatLng(-22.9099, -47.0626)],
    // CD-01 Mooca to XD-01 ABC
    [const LatLng(-23.5489, -46.6125), const LatLng(-23.6200, -46.5900), const LatLng(-23.6944, -46.5654)],
    // CD-01 Mooca to XD-02 Osasco
    [const LatLng(-23.5489, -46.6125), const LatLng(-23.5200, -46.7100), const LatLng(-23.5329, -46.7920)],
  ];

  bool get _isDarkMap => _mapDarkOverride ?? AppColors.isDark;

  void _toggleMapTheme() {
    setState(() {
      _mapDarkOverride = !_isDarkMap;
    });
  }

  late List<RealMapStop> _stops;
  late LatLng _currentCourierLocation;

  // Initial São Paulo distribution stops
  static List<RealMapStop> get _initialStops => [
    RealMapStop(
      order: 0,
      title: 'Distribution Center (Hub CD-01)',
      streetAddress: 'Av. das Nações Unidas, 14401 - Chácara Santo Antônio, São Paulo - SP',
      recipient: 'Central Logistics Dispatch',
      trackingCode: 'OE-HUB-SP01',
      status: 'DEPARTED',
      point: const LatLng(-23.6231, -46.7001),
      isHub: true,
      eta: 'Departed 07:45',
    ),
    RealMapStop(
      order: 1,
      title: 'Stop 1: Bela Vista Executive Center',
      streetAddress: 'Av. Paulista, 1000 - Bela Vista, São Paulo - SP',
      recipient: 'Mariana Costa (Apex Tech)',
      trackingCode: 'OE-BR-99201',
      status: 'DELIVERED',
      point: const LatLng(-23.5653, -46.6517),
      eta: 'Delivered 08:32',
    ),
    RealMapStop(
      order: 2,
      title: 'Stop 2: Consolação Coworking',
      streetAddress: 'Rua da Consolação, 2411 - Consolação, São Paulo - SP',
      recipient: 'Felipe Alcantara (Omni Lab)',
      trackingCode: 'OE-BR-99202',
      status: 'DELIVERED',
      point: const LatLng(-23.5539, -46.6588),
      eta: 'Delivered 09:05',
    ),
    RealMapStop(
      order: 3,
      title: 'Stop 3: Jardins Flagship Store',
      streetAddress: 'Rua Oscar Freire, 900 - Cerqueira César, São Paulo - SP',
      recipient: 'Camila Drummond',
      trackingCode: 'OE-BR-99203',
      status: 'OUT FOR DELIVERY',
      point: const LatLng(-23.5621, -46.6693),
      eta: 'ETA 15 mins (09:40)',
    ),
    RealMapStop(
      order: 4,
      title: 'Stop 4: Faria Lima Financial Tower',
      streetAddress: 'Av. Brigadeiro Faria Lima, 3477 - Itaim Bibi, São Paulo - SP',
      recipient: 'Rodrigo Siqueira (Capital Partners)',
      trackingCode: 'OE-BR-99204',
      status: 'IN TRANSIT',
      point: const LatLng(-23.5855, -46.6828),
      eta: 'ETA 45 mins (10:10)',
    ),
    RealMapStop(
      order: 5,
      title: 'Stop 5: Berrini Tech Plaza',
      streetAddress: 'Av. Eng. Luís Carlos Berrini, 105 - Brooklin, São Paulo - SP',
      recipient: 'Juliana Mendes',
      trackingCode: 'OE-BR-99205',
      status: 'IN TRANSIT',
      point: const LatLng(-23.6042, -46.6953),
      eta: 'ETA 1h 15m (10:45)',
    ),
  ];

  @override
  void initState() {
    super.initState();
    _currentCourierLocation = const LatLng(-23.5585, -46.6635);
    _buildStopsFromShipments();
  }

  @override
  void didUpdateWidget(RealInteractiveMap oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (widget.selectedShipment?.id != oldWidget.selectedShipment?.id ||
        widget.allShipments?.length != oldWidget.allShipments?.length) {
      _buildStopsFromShipments();
    }
  }

  void _buildStopsFromShipments() {
    if (widget.allShipments != null && widget.allShipments!.isNotEmpty) {
      final list = <RealMapStop>[];
      for (int i = 0; i < widget.allShipments!.length; i++) {
        final s = widget.allShipments![i];
        LatLng pt;
        if (s.routeHistory.isNotEmpty) {
          pt = LatLng(s.routeHistory.last.latitude, s.routeHistory.last.longitude);
        } else {
          final c = s.carrierName.toLowerCase();
          if (c.contains('total')) {
            pt = const LatLng(-23.5855, -46.6828); // Faria Lima
          } else if (c.contains('sequoia')) {
            pt = const LatLng(-23.6042, -46.6953); // Berrini
          } else {
            pt = const LatLng(-23.5614, -46.6560); // Paulista
          }
        }

        list.add(RealMapStop(
          order: i + 1,
          title: '${s.carrierName} • ${s.trackingNumber}',
          streetAddress: s.destinationAddress ?? 'São Paulo - SP',
          recipient: 'Verified Client (Doorstep)',
          trackingCode: s.trackingNumber,
          status: s.status.toUpperCase(),
          point: pt,
          eta: s.status == 'Delivered' ? 'Delivered' : 'ETA 35 mins',
        ));
      }
      _stops = list;
    } else {
      _stops = _initialStops;
    }

    if (widget.selectedShipment != null) {
      final s = widget.selectedShipment!;
      final match = _stops.where((st) => st.trackingCode == s.trackingNumber).firstOrNull;
      if (match != null) {
        _selectedStop = match;
        _currentCourierLocation = match.point;
      }
    } else if (_stops.isNotEmpty) {
      _selectedStop = _stops.first;
      _currentCourierLocation = _stops.first.point;
    }

    WidgetsBinding.instance.addPostFrameCallback((_) {
      if (mounted) {
        _mapController.move(_currentCourierLocation, 14.0);
      }
    });
  }

  @override
  void dispose() {
    _simulationTimer?.cancel();
    _searchController.dispose();
    super.dispose();
  }

  void _zoomIn() {
    _mapController.move(_mapController.camera.center, _mapController.camera.zoom + 1);
  }

  void _zoomOut() {
    _mapController.move(_mapController.camera.center, _mapController.camera.zoom - 1);
  }

  void _centerCourier() {
    _mapController.move(_currentCourierLocation, 14.5);
  }

  void _toggleSimulation() {
    if (_isSimulating) {
      _simulationTimer?.cancel();
      setState(() => _isSimulating = false);
    } else {
      setState(() => _isSimulating = true);
      _simulationTimer = Timer.periodic(const Duration(milliseconds: 900), (timer) {
        if (!mounted) return;
        setState(() {
          _simulationStep = (_simulationStep + 1) % 40;
          // Interpolate courier along route
          final p1 = _stops[2].point;
          final p2 = _stops[3].point;
          final p3 = _stops[4].point;

          final t = (_simulationStep % 20) / 20.0;
          if (_simulationStep < 20) {
            _currentCourierLocation = LatLng(
              p1.latitude + (p2.latitude - p1.latitude) * t,
              p1.longitude + (p2.longitude - p1.longitude) * t,
            );
            _courierSpeed = 36.0 + (t * 18.0);
            _courierHeading = 65.0;
          } else {
            _currentCourierLocation = LatLng(
              p2.latitude + (p3.latitude - p2.latitude) * t,
              p2.longitude + (p3.longitude - p2.longitude) * t,
            );
            _courierSpeed = 48.0 - (t * 12.0);
            _courierHeading = 145.0;
          }
        });
      });
    }
  }

  void _resetSimulation() {
    _simulationTimer?.cancel();
    setState(() {
      _isSimulating = false;
      _simulationStep = 0;
      _currentCourierLocation = const LatLng(-23.5585, -46.6635);
      _courierSpeed = 42.0;
    });
    _mapController.move(_currentCourierLocation, 14.0);
  }

  void _confirmStopDelivery(RealMapStop stop) {
    setState(() {
      stop.status = 'DELIVERED';
      stop.eta = 'Delivered Just Now';
    });
    ScaffoldMessenger.of(context).showSnackBar(
      SnackBar(
        content: Text('Delivery Handover Confirmed for ${stop.title}! Custody transferred to ${stop.recipient}.'),
        backgroundColor: AppColors.success,
      ),
    );
  }

  void _showAddStopDialog() {
    final canManageRoutes = UserSessionController.instance.hasAnyPermission([
      AppPermission.shippingManageRoutes,
      AppPermission.shippingDispatch,
    ]);

    if (!canManageRoutes) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(
          content: Text('Action Blocked: shippingManageRoutes permission required to dispatch dynamic stops.'),
          backgroundColor: AppColors.warning,
        ),
      );
      return;
    }

    String preset = 'Pinheiros Innovation Hub';

    showDialog(
      context: context,
      builder: (ctx) => StatefulBuilder(
        builder: (context, setDlgState) => AlertDialog(
          backgroundColor: AppColors.surface,
          title: Row(
            children: [
              const Icon(Icons.add_location_alt, color: AppColors.primary),
              const SizedBox(width: 10),
              Text('Dispatch Dynamic Delivery Stop', style: AppTypography.h2),
            ],
          ),
          content: Column(
            mainAxisSize: MainAxisSize.min,
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text('Select commercial delivery stop to append to São Paulo route:', style: AppTypography.bodySmall),
              const SizedBox(height: 12),
              DropdownButtonFormField<String>(
                initialValue: preset,
                dropdownColor: AppColors.surface,
                decoration: InputDecoration(
                  labelText: 'São Paulo Destination Hub',
                  border: OutlineInputBorder(borderRadius: BorderRadius.circular(8)),
                ),
                items: const [
                  DropdownMenuItem(value: 'Pinheiros Innovation Hub', child: Text('Pinheiros Hub (Rua dos Pinheiros, 450)')),
                  DropdownMenuItem(value: 'Vila Olímpia FinTech Center', child: Text('Vila Olímpia (Rua Funchal, 200)')),
                  DropdownMenuItem(value: 'Moema Express Hub', child: Text('Moema Express (Av. Ibirapuera, 2100)')),
                ],
                onChanged: (v) {
                  if (v != null) setDlgState(() => preset = v);
                },
              ),
            ],
          ),
          actions: [
            TextButton(onPressed: () => Navigator.pop(ctx), child: const Text('Cancel')),
            ElevatedButton(
              style: ElevatedButton.styleFrom(backgroundColor: AppColors.primary),
              onPressed: () {
                Navigator.pop(ctx);
                _addDynamicStop(preset);
              },
              child: const Text('Add Stop & Re-route', style: TextStyle(color: Colors.white)),
            ),
          ],
        ),
      ),
    );
  }

  void _addDynamicStop(String preset) {
    LatLng pt;
    String addr;
    String recip;
    if (preset.contains('Pinheiros')) {
      pt = const LatLng(-23.5670, -46.6850);
      addr = 'Rua dos Pinheiros, 450 - Pinheiros, São Paulo - SP';
      recip = 'Eduardo Silveira (Next Gen Lab)';
    } else if (preset.contains('Vila Olímpia')) {
      pt = const LatLng(-23.5950, -46.6860);
      addr = 'Rua Funchal, 200 - Vila Olímpia, São Paulo - SP';
      recip = 'Patrícia Rocha (FinTech Hub)';
    } else {
      pt = const LatLng(-23.6020, -46.6620);
      addr = 'Av. Ibirapuera, 2100 - Moema, São Paulo - SP';
      recip = 'Renato Guimarães';
    }

    final newStop = RealMapStop(
      order: _stops.length,
      title: preset,
      streetAddress: addr,
      recipient: recip,
      trackingCode: 'OE-BR-9920${_stops.length}',
      status: 'OUT FOR DELIVERY',
      point: pt,
      eta: 'ETA 55 mins',
    );

    setState(() {
      _stops.add(newStop);
      _selectedStop = newStop;
    });

    _mapController.move(pt, 14.0);
    ScaffoldMessenger.of(context).showSnackBar(
      SnackBar(
        content: Text('$preset added to courier run! Polyline re-routed in real-time.'),
        backgroundColor: AppColors.primary,
      ),
    );
  }

  void _searchAndFocusStop(String query) {
    if (query.trim().isEmpty) return;
    final q = query.toLowerCase();
    final match = _stops.firstWhere(
      (s) => s.title.toLowerCase().contains(q) || s.streetAddress.toLowerCase().contains(q) || s.recipient.toLowerCase().contains(q),
      orElse: () => _stops.first,
    );

    setState(() => _selectedStop = match);
    _mapController.move(match.point, 15.0);
  }

  @override
  Widget build(BuildContext context) {
    final isDark = _isDarkMap;
    final tileUrl = isDark
        ? 'https://basemaps.cartocdn.com/dark_all/{z}/{x}/{y}.png'
        : 'https://basemaps.cartocdn.com/light_all/{z}/{x}/{y}.png';

    final routePoints = (widget.selectedShipment?.routeHistory.isNotEmpty == true)
        ? widget.selectedShipment!.routeHistory.map((w) => LatLng(w.latitude, w.longitude)).toList()
        : _stops.map((s) => s.point).toList();
    if (routePoints.length == 1 && _selectedStop != null && routePoints.first != _selectedStop!.point) {
      routePoints.add(_selectedStop!.point);
    }

    // Simulated traffic corridors in São Paulo
    final trafficCorridors = [
      Polyline(
        points: const [
          LatLng(-23.5539, -46.6588),
          LatLng(-23.5653, -46.6517),
        ],
        strokeWidth: 5.0,
        color: AppColors.warning.withValues(alpha: 0.7),
      ),
      Polyline(
        points: const [
          LatLng(-23.5855, -46.6828),
          LatLng(-23.6042, -46.6953),
        ],
        strokeWidth: 5.0,
        color: AppColors.success.withValues(alpha: 0.7),
      ),
      Polyline(
        points: const [
          LatLng(-23.6231, -46.7001),
          LatLng(-23.6042, -46.6953),
        ],
        strokeWidth: 6.0,
        color: AppColors.error.withValues(alpha: 0.8),
      ),
    ];

    return ClipRRect(
      borderRadius: BorderRadius.circular(12),
      child: Container(
        color: isDark ? const Color(0xFF080C14) : const Color(0xFFF8FAFC),
        child: Stack(
          children: [
            FlutterMap(
              mapController: _mapController,
              options: const MapOptions(
                initialCenter: LatLng(-23.5780, -46.6700),
                initialZoom: 13.0,
                minZoom: 10.0,
                maxZoom: 18.0,
              ),
              children: [
                TileLayer(
                  key: ValueKey(tileUrl),
                  urlTemplate: tileUrl,
                  subdomains: const ['a', 'b', 'c', 'd'],
                  userAgentPackageName: 'io.openecommerce.enterprise',
                ),

                // Traffic Layer (when enabled)
                if (_showTrafficLayer) PolylineLayer(polylines: trafficCorridors),

                // Enterprise Hub Coverage Radii Layer
                if (_showEnterpriseHubs)
                  CircleLayer(
                    circles: _enterpriseHubs.map((hub) {
                      return CircleMarker(
                        point: hub.point,
                        radius: hub.coverageRadiusMeters / 600.0,
                        useRadiusInMeter: false,
                        color: hub.color.withValues(alpha: isDark ? 0.08 : 0.06),
                        borderColor: hub.color.withValues(alpha: isDark ? 0.45 : 0.35),
                        borderStrokeWidth: 1.5,
                      );
                    }).toList(),
                  ),

                // Enterprise Inter-Hub Freight Arteries
                if (_showEnterpriseHubs)
                  PolylineLayer(
                    polylines: _interHubCorridors.map((points) {
                      return Polyline(
                        points: points,
                        strokeWidth: 3.0,
                        color: const Color(0xFF6366F1).withValues(alpha: isDark ? 0.65 : 0.45),
                        strokeCap: StrokeCap.round,
                        pattern: StrokePattern.dashed(segments: const [8, 5]),
                      );
                    }).toList(),
                  ),

                // Main Logistics Route
                PolylineLayer(
                  polylines: [
                    Polyline(
                      points: routePoints,
                      strokeWidth: 4.0,
                      color: AppColors.primary.withValues(alpha: 0.85),
                      strokeCap: StrokeCap.round,
                      strokeJoin: StrokeJoin.round,
                    ),
                  ],
                ),

                // Markers Layer
                MarkerLayer(
                  markers: [
                    // Enterprise Hub Facility Markers
                    if (_showEnterpriseHubs)
                      ..._enterpriseHubs.map((hub) {
                        final isSelected = _selectedHub?.code == hub.code;
                        return Marker(
                          point: hub.point,
                          width: isSelected ? 52 : 40,
                          height: isSelected ? 52 : 40,
                          child: GestureDetector(
                            onTap: () {
                              setState(() {
                                _selectedHub = hub;
                                _selectedStop = null;
                              });
                            },
                            child: AnimatedContainer(
                              duration: const Duration(milliseconds: 200),
                              decoration: BoxDecoration(
                                color: isSelected ? hub.color : (isDark ? const Color(0xFF0F172A) : Colors.white),
                                shape: BoxShape.circle,
                                border: Border.all(color: hub.color, width: 2.2),
                                boxShadow: [
                                  BoxShadow(color: hub.color.withValues(alpha: 0.45), blurRadius: 8),
                                ],
                              ),
                              child: Center(
                                child: Icon(
                                  hub.type == 'AirCargoHub'
                                      ? Icons.flight
                                      : (hub.type == 'CrossDocking' ? Icons.alt_route : Icons.warehouse),
                                  size: isSelected ? 22 : 16,
                                  color: isSelected ? Colors.white : hub.color,
                                ),
                              ),
                            ),
                          ),
                        );
                      }),
                    // Stop Markers
                    ..._stops.map((stop) {
                      final isSelected = _selectedStop?.trackingCode == stop.trackingCode;
                      Color markerColor;
                      if (stop.isHub) {
                        markerColor = AppColors.primary;
                      } else if (stop.status == 'DELIVERED') {
                        markerColor = AppColors.success;
                      } else if (stop.status == 'OUT FOR DELIVERY') {
                        markerColor = AppColors.warning;
                      } else {
                        markerColor = AppColors.textMuted;
                      }

                      return Marker(
                        point: stop.point,
                        width: isSelected ? 48 : 36,
                        height: isSelected ? 48 : 36,
                        child: GestureDetector(
                          onTap: () {
                            setState(() => _selectedStop = stop);
                            widget.onStopSelected?.call(stop);
                          },
                          child: AnimatedContainer(
                            duration: const Duration(milliseconds: 200),
                            decoration: BoxDecoration(
                              color: isSelected ? markerColor : markerColor.withValues(alpha: 0.9),
                              shape: BoxShape.circle,
                              border: Border.all(
                                color: isSelected ? Colors.white : (isDark ? Colors.black : Colors.white),
                                width: isSelected ? 3 : 2,
                              ),
                              boxShadow: [
                                BoxShadow(
                                  color: markerColor.withValues(alpha: isSelected ? 0.6 : 0.3),
                                  blurRadius: isSelected ? 12 : 6,
                                  spreadRadius: isSelected ? 2 : 1,
                                ),
                              ],
                            ),
                            child: Center(
                              child: stop.isHub
                                  ? const Icon(Icons.warehouse_rounded, color: Colors.white, size: 18)
                                  : Text(
                                      '${stop.order}',
                                      style: const TextStyle(
                                        color: Colors.white,
                                        fontWeight: FontWeight.bold,
                                        fontSize: 13,
                                      ),
                                    ),
                            ),
                          ),
                        ),
                      );
                    }),

                    // Real-Time Animated Courier Vehicle Marker
                    Marker(
                      point: _currentCourierLocation,
                      width: 52,
                      height: 52,
                      child: GestureDetector(
                        onTap: () => _centerCourier(),
                        child: Stack(
                          alignment: Alignment.center,
                          children: [
                            Container(
                              width: 50,
                              height: 50,
                              decoration: BoxDecoration(
                                shape: BoxShape.circle,
                                color: AppColors.primary.withValues(alpha: 0.25),
                              ),
                            ),
                            Transform.rotate(
                              angle: _courierHeading * (3.14159 / 180.0),
                              child: Container(
                                width: 34,
                                height: 34,
                                decoration: BoxDecoration(
                                  shape: BoxShape.circle,
                                  color: isDark ? const Color(0xFF0F172A) : Colors.white,
                                  border: Border.all(color: AppColors.primary, width: 2.5),
                                  boxShadow: [
                                    BoxShadow(
                                      color: AppColors.primary.withValues(alpha: 0.5),
                                      blurRadius: 10,
                                      spreadRadius: 2,
                                    ),
                                  ],
                                ),
                                child: const Center(
                                  child: Icon(Icons.two_wheeler, color: AppColors.primary, size: 20),
                                ),
                              ),
                            ),
                          ],
                        ),
                      ),
                    ),
                  ],
                ),
              ],
            ),

            // Top-Left Badge: Map Style, Courier Speed, and Simulation Indicator
            Positioned(
              top: 12,
              left: 12,
              child: GestureDetector(
                onTap: _toggleMapTheme,
                child: Container(
                  padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 6),
                  decoration: BoxDecoration(
                    color: (isDark ? const Color(0xFF0C1018) : Colors.white).withValues(alpha: 0.94),
                    borderRadius: BorderRadius.circular(8),
                    border: Border.all(color: isDark ? const Color(0xFF192030) : const Color(0xFFCBD5E1)),
                    boxShadow: const [
                      BoxShadow(color: Colors.black26, blurRadius: 6, offset: Offset(0, 2)),
                    ],
                  ),
                  child: Row(
                    mainAxisSize: MainAxisSize.min,
                    children: [
                      Container(
                        width: 7,
                        height: 7,
                        decoration: BoxDecoration(
                          color: _isSimulating ? AppColors.warning : (isDark ? AppColors.info : AppColors.primary),
                          shape: BoxShape.circle,
                        ),
                      ),
                      const SizedBox(width: 6),
                      Text(
                        isDark ? 'MAP: BLACK (DARK MATTER)' : 'MAP: WHITE (POSITRON)',
                        style: AppTypography.caption.copyWith(
                          color: isDark ? const Color(0xFFF8FAFC) : const Color(0xFF0F172A),
                          fontWeight: FontWeight.w700,
                          fontSize: 10,
                          letterSpacing: 0.5,
                        ),
                      ),
                      const SizedBox(width: 4),
                      Icon(Icons.swap_horiz, size: 13, color: isDark ? Colors.white70 : Colors.black54),
                      const SizedBox(width: 8),
                      Container(
                        padding: const EdgeInsets.symmetric(horizontal: 5, vertical: 2),
                        decoration: BoxDecoration(
                          color: AppColors.primaryGlow,
                          borderRadius: BorderRadius.circular(4),
                        ),
                        child: Text(
                          '${_courierSpeed.toStringAsFixed(0)} km/h',
                          style: AppTypography.caption.copyWith(
                            color: AppColors.primaryHover,
                            fontWeight: FontWeight.bold,
                            fontSize: 9,
                          ),
                        ),
                      ),
                      if (_isSimulating) ...[
                        const SizedBox(width: 6),
                        Container(
                          padding: const EdgeInsets.symmetric(horizontal: 5, vertical: 2),
                          decoration: BoxDecoration(
                            color: AppColors.warningBg,
                            borderRadius: BorderRadius.circular(4),
                          ),
                          child: Text(
                            'LIVE SIM',
                            style: AppTypography.caption.copyWith(
                              color: AppColors.warning,
                              fontWeight: FontWeight.bold,
                              fontSize: 9,
                            ),
                          ),
                        ),
                      ],
                    ],
                  ),
                ),
              ),
            ),

            // Top-Center Search Input Bar
            Positioned(
              top: 12,
              left: 310,
              right: 250,
              child: Container(
                height: 36,
                decoration: BoxDecoration(
                  color: (isDark ? const Color(0xFF0C1018) : Colors.white).withValues(alpha: 0.94),
                  borderRadius: BorderRadius.circular(8),
                  border: Border.all(color: isDark ? const Color(0xFF192030) : const Color(0xFFCBD5E1)),
                ),
                child: TextField(
                  controller: _searchController,
                  style: TextStyle(fontSize: 12, color: isDark ? Colors.white : Colors.black87),
                  decoration: InputDecoration(
                    hintText: 'Search São Paulo stop (e.g. Paulista, Oscar Freire)...',
                    hintStyle: TextStyle(fontSize: 11, color: isDark ? Colors.white54 : Colors.black45),
                    prefixIcon: const Icon(Icons.search, size: 16),
                    border: InputBorder.none,
                    contentPadding: const EdgeInsets.symmetric(vertical: 8),
                  ),
                  onSubmitted: _searchAndFocusStop,
                ),
              ),
            ),

            // Top-Right Floating Controls (Simulation, Add Stop, Traffic, Theme, Zoom, Re-center)
            Positioned(
              top: 12,
              right: 12,
              child: Row(
                mainAxisSize: MainAxisSize.min,
                children: [
                  _buildMapButton(
                    _isSimulating ? Icons.pause : Icons.play_arrow,
                    _toggleSimulation,
                    tooltip: _isSimulating ? 'Pause Route Simulation' : 'Play Live Route Simulation',
                    iconColor: _isSimulating ? AppColors.warning : AppColors.success,
                  ),
                  const SizedBox(width: 4),
                  _buildMapButton(Icons.restart_alt, _resetSimulation, tooltip: 'Reset Route Simulation'),
                  const SizedBox(width: 4),
                  _buildMapButton(
                    Icons.add_location_alt,
                    _showAddStopDialog,
                    tooltip: 'Dispatch Dynamic Stop (São Paulo)',
                    iconColor: AppColors.primary,
                  ),
                  const SizedBox(width: 4),
                  _buildMapButton(
                    Icons.traffic,
                    () => setState(() => _showTrafficLayer = !_showTrafficLayer),
                    tooltip: _showTrafficLayer ? 'Hide Traffic Layer' : 'Show SP Traffic Layer',
                    iconColor: _showTrafficLayer ? AppColors.error : (isDark ? Colors.white54 : Colors.black54),
                  ),
                  const SizedBox(width: 4),
                  _buildMapButton(
                    Icons.hub_outlined,
                    () => setState(() => _showEnterpriseHubs = !_showEnterpriseHubs),
                    tooltip: _showEnterpriseHubs ? 'Hide Enterprise Hub Network' : 'Show Enterprise Hubs & Coverage Radii',
                    iconColor: _showEnterpriseHubs ? const Color(0xFF6366F1) : (isDark ? Colors.white54 : Colors.black54),
                  ),
                  const SizedBox(width: 4),
                  _buildMapButton(
                    isDark ? Icons.light_mode : Icons.dark_mode,
                    _toggleMapTheme,
                    tooltip: isDark ? 'Switch to White Map (Positron)' : 'Switch to Black Map (Dark Matter)',
                    iconColor: isDark ? Colors.amber : AppColors.primary,
                  ),
                  const SizedBox(width: 4),
                  _buildMapButton(Icons.add, _zoomIn, tooltip: 'Zoom In'),
                  const SizedBox(width: 4),
                  _buildMapButton(Icons.remove, _zoomOut, tooltip: 'Zoom Out'),
                  const SizedBox(width: 4),
                  _buildMapButton(Icons.my_location, _centerCourier, tooltip: 'Center on Active Courier'),
                ],
              ),
            ),

            // Address Card Overlay at bottom with Action Handover Button
            if (_selectedStop != null)
              Positioned(
                bottom: 14,
                left: 14,
                right: 14,
                child: Container(
                  padding: const EdgeInsets.all(14),
                  decoration: BoxDecoration(
                    color: (isDark ? const Color(0xFF0C1018) : Colors.white).withValues(alpha: 0.96),
                    borderRadius: BorderRadius.circular(10),
                    border: Border.all(color: isDark ? const Color(0xFF192030) : const Color(0xFFCBD5E1)),
                    boxShadow: const [
                      BoxShadow(color: Colors.black26, blurRadius: 10, offset: Offset(0, 4)),
                    ],
                  ),
                  child: Row(
                    children: [
                      Container(
                        width: 40,
                        height: 40,
                        decoration: BoxDecoration(
                          color: _selectedStop!.isHub ? AppColors.primaryGlow : AppColors.surfaceElevated,
                          borderRadius: BorderRadius.circular(8),
                          border: Border.all(color: AppColors.border),
                        ),
                        child: Center(
                          child: Icon(
                            _selectedStop!.isHub ? Icons.warehouse_rounded : Icons.location_on_outlined,
                            color: AppColors.primaryHover,
                            size: 22,
                          ),
                        ),
                      ),
                      const SizedBox(width: 14),
                      Expanded(
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          mainAxisSize: MainAxisSize.min,
                          children: [
                            Wrap(
                              crossAxisAlignment: WrapCrossAlignment.center,
                              spacing: 8,
                              runSpacing: 4,
                              children: [
                                Text(
                                  _selectedStop!.title,
                                  style: AppTypography.bodyMedium.copyWith(
                                    fontWeight: FontWeight.bold,
                                    color: AppColors.textPrimary,
                                  ),
                                ),
                                Container(
                                  padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 2),
                                  decoration: BoxDecoration(
                                    color: _selectedStop!.status == 'DELIVERED'
                                        ? AppColors.success.withValues(alpha: 0.15)
                                        : (_selectedStop!.status == 'OUT FOR DELIVERY'
                                            ? AppColors.warning.withValues(alpha: 0.15)
                                            : AppColors.surfaceElevated),
                                    borderRadius: BorderRadius.circular(4),
                                  ),
                                  child: Text(
                                    _selectedStop!.status,
                                    style: AppTypography.caption.copyWith(
                                      color: _selectedStop!.status == 'DELIVERED'
                                          ? AppColors.success
                                          : (_selectedStop!.status == 'OUT FOR DELIVERY'
                                              ? AppColors.warning
                                              : AppColors.textMuted),
                                      fontWeight: FontWeight.bold,
                                      fontSize: 9,
                                    ),
                                  ),
                                ),
                                Text(
                                  _selectedStop!.eta,
                                  style: AppTypography.caption.copyWith(
                                    color: AppColors.primaryHover,
                                    fontWeight: FontWeight.w600,
                                  ),
                                ),
                              ],
                            ),
                            const SizedBox(height: 4),
                            Text(
                              _selectedStop!.streetAddress,
                              style: AppTypography.bodySmall.copyWith(color: AppColors.textSecondary),
                              maxLines: 1,
                              overflow: TextOverflow.ellipsis,
                            ),
                            const SizedBox(height: 2),
                            Wrap(
                              spacing: 12,
                              runSpacing: 2,
                              children: [
                                Text('Recipient: ${_selectedStop!.recipient}', style: AppTypography.caption.copyWith(color: AppColors.textMuted)),
                                Text('Tracking: ${_selectedStop!.trackingCode}', style: AppTypography.monoSmall.copyWith(color: AppColors.textPrimary, fontSize: 10)),
                              ],
                            ),
                          ],
                        ),
                      ),
                      const SizedBox(width: 14),
                      if (!_selectedStop!.isHub && _selectedStop!.status != 'DELIVERED')
                        ElevatedButton.icon(
                          icon: const Icon(Icons.check_circle_outline, size: 16, color: Colors.white),
                          label: const Text('Confirm Handover', style: TextStyle(color: Colors.white, fontSize: 11)),
                          style: ElevatedButton.styleFrom(
                            backgroundColor: AppColors.success,
                            padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 8),
                          ),
                          onPressed: () => _confirmStopDelivery(_selectedStop!),
                        ),
                    ],
                  ),
                ),
              ),

            // Enterprise Logistics Hub Inspector Card at bottom
            if (_selectedHub != null)
              Positioned(
                bottom: 14,
                left: 14,
                right: 14,
                child: _buildEnterpriseHubInspectorCard(_selectedHub!, isDark),
              ),
          ],
        ),
      ),
    );
  }

  Widget _buildEnterpriseHubInspectorCard(EnterpriseHubMapItem hub, bool isDark) {
    return Container(
      padding: const EdgeInsets.all(14),
      decoration: BoxDecoration(
        color: (isDark ? const Color(0xFF0C1018) : Colors.white).withValues(alpha: 0.96),
        borderRadius: BorderRadius.circular(10),
        border: Border.all(color: hub.color.withValues(alpha: 0.6)),
        boxShadow: const [
          BoxShadow(color: Colors.black26, blurRadius: 10, offset: Offset(0, 4)),
        ],
      ),
      child: Column(
        mainAxisSize: MainAxisSize.min,
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            children: [
              Container(
                width: 38,
                height: 38,
                decoration: BoxDecoration(
                  color: hub.color.withValues(alpha: 0.15),
                  borderRadius: BorderRadius.circular(8),
                  border: Border.all(color: hub.color),
                ),
                child: Center(
                  child: Icon(
                    hub.type == 'AirCargoHub' ? Icons.flight : (hub.type == 'CrossDocking' ? Icons.alt_route : Icons.warehouse),
                    color: hub.color,
                    size: 20,
                  ),
                ),
              ),
              const SizedBox(width: 12),
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Row(
                      children: [
                        Text(hub.code, style: AppTypography.mono.copyWith(fontWeight: FontWeight.bold, fontSize: 13, color: hub.color)),
                        const SizedBox(width: 8),
                        Text(hub.name, style: AppTypography.bodyMedium.copyWith(fontWeight: FontWeight.bold)),
                      ],
                    ),
                    Text(
                      '${hub.type} • ${hub.city} • Lat: ${hub.point.latitude.toStringAsFixed(4)}, Lon: ${hub.point.longitude.toStringAsFixed(4)} • ${(hub.coverageRadiusMeters / 1000).toStringAsFixed(0)} km Coverage Zone',
                      style: AppTypography.caption.copyWith(color: AppColors.textMuted, fontSize: 11),
                    ),
                  ],
                ),
              ),
              IconButton(
                icon: const Icon(Icons.close, size: 18),
                onPressed: () => setState(() => _selectedHub = null),
              ),
            ],
          ),
          const SizedBox(height: 10),
          Row(
            mainAxisAlignment: MainAxisAlignment.spaceBetween,
            children: [
              Text('Warehouse Storage Capacity', style: AppTypography.caption.copyWith(fontWeight: FontWeight.w600)),
              Text(
                '${hub.currentInventoryUnits} / ${hub.capacityUnits} Units (${hub.utilizationPercentage.toStringAsFixed(1)}%)',
                style: AppTypography.mono.copyWith(fontWeight: FontWeight.bold, fontSize: 11, color: hub.color),
              ),
            ],
          ),
          const SizedBox(height: 4),
          ClipRRect(
            borderRadius: BorderRadius.circular(4),
            child: LinearProgressIndicator(
              value: (hub.currentInventoryUnits / hub.capacityUnits).clamp(0.0, 1.0),
              backgroundColor: isDark ? const Color(0xFF192030) : const Color(0xFFE2E8F0),
              valueColor: AlwaysStoppedAnimation<Color>(hub.color),
              minHeight: 6,
            ),
          ),
          const SizedBox(height: 8),
          Wrap(
            spacing: 16,
            children: [
              Text('Docks: ${hub.activeDocks}/${hub.totalDocks} Active', style: AppTypography.caption.copyWith(fontWeight: FontWeight.w600)),
              Text('Assigned Fleet: ${hub.fleetCount} Units', style: AppTypography.caption.copyWith(fontWeight: FontWeight.w600)),
              Text('Coverage: ${(hub.coverageRadiusMeters / 1000).toStringAsFixed(0)} km', style: AppTypography.caption.copyWith(fontWeight: FontWeight.w600)),
            ],
          ),
        ],
      ),
    );
  }

  Widget _buildMapButton(IconData icon, VoidCallback onPressed, {required String tooltip, Color? iconColor}) {
    final isDark = _isDarkMap;
    return Tooltip(
      message: tooltip,
      child: Material(
        color: (isDark ? const Color(0xFF0C1018) : Colors.white).withValues(alpha: 0.94),
        borderRadius: BorderRadius.circular(8),
        child: InkWell(
          onTap: onPressed,
          borderRadius: BorderRadius.circular(8),
          child: Container(
            width: 36,
            height: 36,
            decoration: BoxDecoration(
              borderRadius: BorderRadius.circular(8),
              border: Border.all(color: isDark ? const Color(0xFF192030) : const Color(0xFFCBD5E1)),
            ),
            child: Icon(icon, size: 18, color: iconColor ?? (isDark ? const Color(0xFFF8FAFC) : const Color(0xFF0F172A))),
          ),
        ),
      ),
    );
  }
}
