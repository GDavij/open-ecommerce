import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import '../../core/theme/app_colors.dart';
import '../../core/theme/app_layout.dart';
import '../../core/theme/app_typography.dart';

/// Item descriptor for [AccessibleTabStrip].
class AccessibleTabItem {
  final String label;
  final IconData? icon;

  const AccessibleTabItem({required this.label, this.icon});
}

/// Accessible, animated horizontal tab strip with lateral arrow buttons and
/// keyboard Left/Right arrow navigation, following the Open Ecommerce Design System.
class AccessibleTabStrip extends StatefulWidget {
  final List<AccessibleTabItem> tabs;
  final TabController? controller;
  final int? selectedIndex;
  final ValueChanged<int>? onChanged;

  const AccessibleTabStrip({
    super.key,
    required this.tabs,
    this.controller,
    this.selectedIndex,
    this.onChanged,
  }) : assert(controller != null || (selectedIndex != null && onChanged != null));

  @override
  State<AccessibleTabStrip> createState() => _AccessibleTabStripState();
}

class _AccessibleTabStripState extends State<AccessibleTabStrip> {
  final ScrollController _scrollController = ScrollController();
  final List<GlobalKey> _tabKeys = [];

  int get _activeIndex =>
      widget.controller?.index ?? widget.selectedIndex ?? 0;

  @override
  void initState() {
    super.initState();
    _syncKeys();
    widget.controller?.addListener(_onControllerTick);
  }

  @override
  void didUpdateWidget(covariant AccessibleTabStrip oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (oldWidget.controller != widget.controller) {
      oldWidget.controller?.removeListener(_onControllerTick);
      widget.controller?.addListener(_onControllerTick);
    }
    if (oldWidget.tabs.length != widget.tabs.length) {
      _syncKeys();
    }
  }

  void _syncKeys() {
    _tabKeys
      ..clear()
      ..addAll(List.generate(widget.tabs.length, (_) => GlobalKey()));
  }

  void _onControllerTick() {
    if (!mounted) return;
    setState(() {});
    _scrollTabIntoView(_activeIndex);
  }

  @override
  void dispose() {
    widget.controller?.removeListener(_onControllerTick);
    _scrollController.dispose();
    super.dispose();
  }

  void _selectIndex(int index) {
    if (index < 0 || index >= widget.tabs.length) return;
    if (widget.controller != null) {
      widget.controller!.animateTo(index);
    } else {
      widget.onChanged?.call(index);
    }
    _scrollTabIntoView(index);
  }

  void _scrollTabIntoView(int index) {
    if (index < 0 || index >= _tabKeys.length) return;
    final ctx = _tabKeys[index].currentContext;
    if (ctx == null) return;
    Scrollable.ensureVisible(
      ctx,
      alignment: 0.5,
      duration: AppLayout.effectiveDuration(context, AppLayout.motionStandard),
      curve: AppLayout.motionCurve,
    );
  }

  @override
  Widget build(BuildContext context) {
    final active = _activeIndex.clamp(0, widget.tabs.length - 1);
    final duration = AppLayout.effectiveDuration(context, AppLayout.motionFast);

    return CallbackShortcuts(
      bindings: {
        const SingleActivator(LogicalKeyboardKey.arrowLeft): () =>
            _selectIndex(active - 1),
        const SingleActivator(LogicalKeyboardKey.arrowRight): () =>
            _selectIndex(active + 1),
      },
      child: FocusTraversalGroup(
        child: Container(
          height: AppLayout.controlHeight + 8,
          padding: const EdgeInsets.all(4),
          decoration: BoxDecoration(
            color: AppColors.surfaceElevated,
            borderRadius: BorderRadius.circular(AppLayout.radiusCard - 2),
            border: Border.all(color: AppColors.border),
          ),
          child: Row(
            children: [
              _ArrowNavButton(
                icon: Icons.chevron_left_rounded,
                tooltip: 'Previous tab',
                enabled: active > 0,
                onPressed: () => _selectIndex(active - 1),
              ),
              const SizedBox(width: 4),
              Expanded(
                child: ClipRect(
                  child: SingleChildScrollView(
                  controller: _scrollController,
                  scrollDirection: Axis.horizontal,
                  child: Row(
                    children: List.generate(widget.tabs.length, (index) {
                      final tab = widget.tabs[index];
                      final isSelected = index == active;
                      return Padding(
                        padding: EdgeInsets.only(right: index < widget.tabs.length - 1 ? 4 : 0),
                        child: Semantics(
                          key: _tabKeys[index],
                          button: true,
                          selected: isSelected,
                          label: tab.label,
                          child: InkWell(
                            borderRadius:
                                BorderRadius.circular(AppLayout.radiusControl),
                            onTap: () => _selectIndex(index),
                            child: AnimatedContainer(
                              duration: duration,
                              curve: AppLayout.motionCurve,
                              height: AppLayout.controlHeight,
                              padding: const EdgeInsets.symmetric(horizontal: 14),
                              decoration: BoxDecoration(
                                color: isSelected
                                    ? AppColors.primary
                                    : Colors.transparent,
                                borderRadius:
                                    BorderRadius.circular(AppLayout.radiusControl),
                                boxShadow: isSelected
                                    ? [
                                        BoxShadow(
                                          color: AppColors.primary
                                              .withValues(alpha: 0.22),
                                          blurRadius: 8,
                                          offset: const Offset(0, 2),
                                        ),
                                      ]
                                    : null,
                              ),
                              child: Row(
                                mainAxisSize: MainAxisSize.min,
                                children: [
                                  if (tab.icon != null) ...[
                                    Icon(
                                      tab.icon,
                                      size: 16,
                                      color: isSelected
                                          ? Colors.white
                                          : AppColors.textSecondary,
                                    ),
                                    const SizedBox(width: 6),
                                  ],
                                  Text(
                                    tab.label,
                                    style: AppTypography.bodyMedium.copyWith(
                                      fontWeight: isSelected
                                          ? FontWeight.w600
                                          : FontWeight.w500,
                                      color: isSelected
                                          ? Colors.white
                                          : AppColors.textSecondary,
                                    ),
                                  ),
                                ],
                              ),
                            ),
                          ),
                        ),
                      );
                    }),
                  ),
                ),
                ),
              ),
              const SizedBox(width: 4),
              _ArrowNavButton(
                icon: Icons.chevron_right_rounded,
                tooltip: 'Next tab',
                enabled: active < widget.tabs.length - 1,
                onPressed: () => _selectIndex(active + 1),
              ),
            ],
          ),
        ),
      ),
    );
  }
}

class _ArrowNavButton extends StatelessWidget {
  final IconData icon;
  final String tooltip;
  final bool enabled;
  final VoidCallback onPressed;

  const _ArrowNavButton({
    required this.icon,
    required this.tooltip,
    required this.enabled,
    required this.onPressed,
  });

  @override
  Widget build(BuildContext context) {
    return Semantics(
      button: true,
      enabled: enabled,
      label: tooltip,
      child: Tooltip(
        message: tooltip,
        child: Material(
          color: AppColors.surface,
          borderRadius: BorderRadius.circular(AppLayout.radiusControl),
          child: InkWell(
            onTap: enabled ? onPressed : null,
            borderRadius: BorderRadius.circular(AppLayout.radiusControl),
            child: SizedBox(
              width: AppLayout.compactControlHeight,
              height: AppLayout.controlHeight,
              child: Icon(
                icon,
                size: 20,
                color: enabled ? AppColors.textPrimary : AppColors.textDisabled,
              ),
            ),
          ),
        ),
      ),
    );
  }
}
