import 'package:flutter/material.dart';
import '../../core/models/shipment_model.dart';
import '../../core/theme/app_colors.dart';
import '../../core/theme/app_typography.dart';

class LiveRadarMap extends StatefulWidget {
  final ShipmentModel shipment;
  final bool isInteractive;

  const LiveRadarMap({
    super.key,
    required this.shipment,
    this.isInteractive = true,
  });

  @override
  State<LiveRadarMap> createState() => _LiveRadarMapState();
}

class _LiveRadarMapState extends State<LiveRadarMap> with SingleTickerProviderStateMixin {
  late AnimationController _sonarController;

  @override
  void initState() {
    super.initState();
    _sonarController = AnimationController(
      vsync: this,
      duration: const Duration(milliseconds: 2000),
    )..repeat();
  }

  @override
  void dispose() {
    _sonarController.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final isDark = AppColors.isDark;
    final waypoints = widget.shipment.routeHistory;
    final lastLocation = waypoints.isNotEmpty ? waypoints.last : null;

    return Container(
      decoration: BoxDecoration(
        color: isDark ? const Color(0xFF070A10) : const Color(0xFFF1F5F9),
        borderRadius: BorderRadius.circular(12),
        border: Border.all(color: AppColors.border),
      ),
      child: ClipRRect(
        borderRadius: BorderRadius.circular(12),
        child: Stack(
          children: [
            // Custom Canvas Vector Map
            AnimatedBuilder(
              animation: _sonarController,
              builder: (context, _) {
                return CustomPaint(
                  painter: _RadarMapPainter(
                    pulseValue: _sonarController.value,
                    waypoints: waypoints,
                    isDark: isDark,
                  ),
                  size: Size.infinite,
                );
              },
            ),

            // Top Status Overlay
            Positioned(
              top: 16,
              left: 16,
              right: 16,
              child: Wrap(
                alignment: WrapAlignment.spaceBetween,
                crossAxisAlignment: WrapCrossAlignment.center,
                spacing: 8,
                runSpacing: 4,
                children: [
                  Container(
                    padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 8),
                    decoration: BoxDecoration(
                      color: AppColors.surfaceElevated.withValues(alpha: 0.9),
                      borderRadius: BorderRadius.circular(8),
                      border: Border.all(color: AppColors.border),
                    ),
                    child: Row(
                      mainAxisSize: MainAxisSize.min,
                      children: [
                        Container(
                          width: 8,
                          height: 8,
                          decoration: BoxDecoration(
                            color: AppColors.success,
                            shape: BoxShape.circle,
                          ),
                        ),
                        const SizedBox(width: 8),
                        Flexible(
                          child: Text(
                            'LIVE TELEMETRY',
                            style: AppTypography.caption.copyWith(color: AppColors.textPrimary),
                            overflow: TextOverflow.ellipsis,
                          ),
                        ),
                      ],
                    ),
                  ),
                  if (lastLocation?.speed != null)
                    Container(
                      padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 6),
                      decoration: BoxDecoration(
                        color: AppColors.surfaceElevated.withValues(alpha: 0.9),
                        borderRadius: BorderRadius.circular(8),
                        border: Border.all(color: AppColors.border),
                      ),
                      child: Text(
                        '${lastLocation!.speed!.toStringAsFixed(1)} km/h',
                        style: AppTypography.code.copyWith(color: AppColors.info),
                      ),
                    ),
                ],
              ),
            ),

            // Bottom Coordinates telemetry bar
            Positioned(
              bottom: 16,
              left: 16,
              right: 16,
              child: Container(
                padding: const EdgeInsets.all(12),
                decoration: BoxDecoration(
                  color: AppColors.surface.withValues(alpha: 0.92),
                  borderRadius: BorderRadius.circular(8),
                  border: Border.all(color: AppColors.border),
                ),
                child: Wrap(
                  alignment: WrapAlignment.spaceBetween,
                  crossAxisAlignment: WrapCrossAlignment.center,
                  spacing: 8,
                  runSpacing: 4,
                  children: [
                    Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Text('COURIER GPS COORDINATES', style: AppTypography.caption),
                        const SizedBox(height: 2),
                        Text(
                          lastLocation != null
                              ? '${lastLocation.latitude.toStringAsFixed(5)}, ${lastLocation.longitude.toStringAsFixed(5)}'
                              : '-23.55052, -46.63330 (São Paulo Hub)',
                          style: AppTypography.code,
                        ),
                      ],
                    ),
                    Column(
                      crossAxisAlignment: CrossAxisAlignment.end,
                      children: [
                        Text('STATUS', style: AppTypography.caption),
                        const SizedBox(height: 2),
                        Text(widget.shipment.status.toUpperCase(), style: AppTypography.code.copyWith(color: AppColors.primaryHover)),
                      ],
                    ),
                  ],
                ),
              ),
            ),
          ],
        ),
      ),
    );
  }
}

class _RadarMapPainter extends CustomPainter {
  final double pulseValue;
  final List<WaypointModel> waypoints;
  final bool isDark;

  _RadarMapPainter({
    required this.pulseValue,
    required this.waypoints,
    this.isDark = true,
  });

  @override
  void paint(Canvas canvas, Size size) {
    final gridPaint = Paint()
      ..color = isDark ? const Color(0xFF131D2E) : const Color(0xFFCBD5E1)
      ..strokeWidth = 1.0;

    // 1. Draw stylized grid lines
    const spacing = 36.0;
    for (double x = 0; x < size.width; x += spacing) {
      canvas.drawLine(Offset(x, 0), Offset(x, size.height), gridPaint);
    }
    for (double y = 0; y < size.height; y += spacing) {
      canvas.drawLine(Offset(0, y), Offset(size.width, y), gridPaint);
    }

    // 2. Center & Courier position simulation
    final center = Offset(size.width * 0.52, size.height * 0.48);
    final origin = Offset(size.width * 0.22, size.height * 0.72);
    final destination = Offset(size.width * 0.78, size.height * 0.26);

    // 3. Draw route line with glow
    final routePaint = Paint()
      ..color = AppColors.primary.withValues(alpha: 0.8)
      ..strokeWidth = 3.0
      ..strokeCap = StrokeCap.round
      ..style = PaintingStyle.stroke;

    final routePath = Path()
      ..moveTo(origin.dx, origin.dy)
      ..quadraticBezierTo(size.width * 0.35, size.height * 0.55, center.dx, center.dy);

    final dashedPaint = Paint()
      ..color = AppColors.borderHover
      ..strokeWidth = 2.0
      ..style = PaintingStyle.stroke;

    final remainingPath = Path()
      ..moveTo(center.dx, center.dy)
      ..quadraticBezierTo(size.width * 0.65, size.height * 0.40, destination.dx, destination.dy);

    canvas.drawPath(routePath, routePaint);
    canvas.drawPath(remainingPath, dashedPaint);

    // 4. Draw Origin & Destination nodes
    final nodePaint = Paint()..color = AppColors.textSecondary;
    canvas.drawCircle(origin, 4, nodePaint);
    canvas.drawCircle(destination, 6, Paint()..color = AppColors.success);

    // 5. Sonar pulse around courier position
    final pulseRadius = 12.0 + (pulseValue * 28.0);
    final pulsePaint = Paint()
      ..color = AppColors.primary.withValues(alpha: (1.0 - pulseValue).clamp(0.0, 1.0) * 0.6)
      ..style = PaintingStyle.stroke
      ..strokeWidth = 2.0;

    canvas.drawCircle(center, pulseRadius, pulsePaint);

    // Courier core indicator
    final courierPaint = Paint()..color = AppColors.primary;
    canvas.drawCircle(center, 7, courierPaint);
    canvas.drawCircle(center, 3, Paint()..color = Colors.white);
  }

  @override
  bool shouldRepaint(covariant _RadarMapPainter oldDelegate) => true;
}
