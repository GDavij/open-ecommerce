import 'package:flutter/material.dart';
import '../../core/theme/app_colors.dart';
import '../../core/theme/app_typography.dart';

class StatusBadge extends StatefulWidget {
  final String status;
  final bool isLivePulse;

  const StatusBadge({
    super.key,
    required this.status,
    this.isLivePulse = false,
  });

  @override
  State<StatusBadge> createState() => _StatusBadgeState();
}

class _StatusBadgeState extends State<StatusBadge> with SingleTickerProviderStateMixin {
  late AnimationController _pulseController;
  late Animation<double> _pulseAnimation;

  @override
  void initState() {
    super.initState();
    _pulseController = AnimationController(
      vsync: this,
      duration: const Duration(milliseconds: 1400),
    )..repeat(reverse: true);

    _pulseAnimation = Tween<double>(begin: 0.4, end: 1.0).animate(
      CurvedAnimation(parent: _pulseController, curve: Curves.easeInOut),
    );
  }

  @override
  void dispose() {
    _pulseController.dispose();
    super.dispose();
  }

  (Color bg, Color border, Color text, String label) _resolveStyle() {
    switch (widget.status.toLowerCase()) {
      case 'intransit':
      case 'in transit':
        return (AppColors.infoBg, AppColors.info.withValues(alpha: 0.3), AppColors.info, 'IN TRANSIT');
      case 'outfordelivery':
      case 'out for delivery':
        return (AppColors.primaryGlow, AppColors.primary.withValues(alpha: 0.4), AppColors.primaryHover, 'OUT FOR DELIVERY');
      case 'delivered':
      case 'authorized':
      case 'verified':
        return (AppColors.successBg, AppColors.successBorder, AppColors.success, widget.status.toUpperCase());
      case 'fiscalhold':
      case 'fiscal hold':
      case 'returnedtosender':
      case 'returned to sender':
        return (AppColors.errorBg, AppColors.error.withValues(alpha: 0.4), AppColors.error, widget.status.toUpperCase());
      case 'pending':
      case 'pendingauthorization':
      case 'preparing':
        return (AppColors.warningBg, AppColors.warningBorder, AppColors.warning, widget.status.toUpperCase());
      default:
        return (AppColors.surfaceOverlay, AppColors.border, AppColors.textSecondary, widget.status.toUpperCase());
    }
  }

  @override
  Widget build(BuildContext context) {
    final (bg, border, text, label) = _resolveStyle();

    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
      decoration: BoxDecoration(
        color: bg,
        borderRadius: BorderRadius.circular(20),
        border: Border.all(color: border, width: 1),
      ),
      child: Row(
        mainAxisSize: MainAxisSize.min,
        children: [
          if (widget.isLivePulse || widget.status.toLowerCase().contains('transit') || widget.status.toLowerCase().contains('delivery')) ...[
            FadeTransition(
              opacity: _pulseAnimation,
              child: Container(
                width: 6,
                height: 6,
                decoration: BoxDecoration(
                  color: text,
                  shape: BoxShape.circle,
                  boxShadow: [
                    BoxShadow(color: text.withValues(alpha: 0.6), blurRadius: 4, spreadRadius: 1),
                  ],
                ),
              ),
            ),
            const SizedBox(width: 6),
          ],
          Text(
            label,
            style: AppTypography.caption.copyWith(
              color: text,
              fontWeight: FontWeight.w600,
              letterSpacing: 0.5,
            ),
          ),
        ],
      ),
    );
  }
}
