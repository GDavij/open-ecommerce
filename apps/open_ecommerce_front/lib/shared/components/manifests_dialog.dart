import 'package:flutter/material.dart';
import '../../core/models/manifest_model.dart';
import '../../core/models/shipment_model.dart';
import 'package:open_ecommerce_front/domains/shipping/data/shipping_api.dart';
import '../../core/theme/app_colors.dart';
import '../../core/theme/app_typography.dart';
import 'status_badge.dart';

class ManifestsDialog extends StatefulWidget {
  final ShippingApi apiClient;
  final List<ShipmentModel> availableShipments;

  const ManifestsDialog({
    super.key,
    required this.apiClient,
    required this.availableShipments,
  });

  static Future<void> show(
    BuildContext context,
    ShippingApi apiClient,
    List<ShipmentModel> availableShipments,
  ) {
    return showDialog(
      context: context,
      barrierColor: Colors.black.withValues(alpha: 0.8),
      builder: (ctx) => ManifestsDialog(
        apiClient: apiClient,
        availableShipments: availableShipments,
      ),
    );
  }

  @override
  State<ManifestsDialog> createState() => _ManifestsDialogState();
}

class _ManifestsDialogState extends State<ManifestsDialog> {
  List<DeliveryManifestModel> _manifests = [];
  DeliveryManifestModel? _selectedManifest;
  bool _isLoading = true;

  @override
  void initState() {
    super.initState();
    _loadManifests();
  }

  Future<void> _loadManifests() async {
    setState(() => _isLoading = true);
    final data = await widget.apiClient.manifests.getDeliveryManifests();
    if (mounted) {
      setState(() {
        _manifests = data;
        _isLoading = false;
        if (_manifests.isNotEmpty) {
          _selectedManifest = _manifests.first;
        }
      });
    }
  }

  Future<void> _handleDispatch(DeliveryManifestModel manifest) async {
    final updated = await widget.apiClient.manifests.dispatchDeliveryManifest(manifest.id);
    if (updated == null) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(content: Text('Manifest was not dispatched.')),
        );
      }
      return;
    }
    if (mounted) {
      setState(() {
        final idx = _manifests.indexWhere((m) => m.id == manifest.id);
        if (idx != -1) {
          _manifests[idx] = updated;
          _selectedManifest = updated;
        }
      });
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text('Manifest ${manifest.manifestNumber} dispatched!')),
      );
    }
  }

  Future<void> _handleCompleteStop(DeliveryManifestModel manifest, DeliveryManifestStopModel stop) async {
    final updated = await widget.apiClient.manifests.completeManifestStop(manifest.id, stop.shipmentId);
    if (updated == null) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(content: Text('Stop was not completed.')),
        );
      }
      return;
    }
    if (mounted) {
      setState(() {
        final idx = _manifests.indexWhere((m) => m.id == manifest.id);
        if (idx != -1) {
          _manifests[idx] = updated;
          _selectedManifest = updated;
        }
      });
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text('Stop #${stop.sequenceOrder} marked completed!')),
      );
    }
  }

  @override
  Widget build(BuildContext context) {
    final isDesktop = MediaQuery.of(context).size.width >= 800;

    return Dialog(
      backgroundColor: AppColors.surface,
      shape: RoundedRectangleBorder(
        borderRadius: BorderRadius.circular(16),
        side: BorderSide(color: AppColors.border),
      ),
      child: Container(
        width: 860,
        height: 640,
        padding: const EdgeInsets.all(24),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            _buildHeader(),
            const SizedBox(height: 16),
            Divider(color: AppColors.border, height: 1),
            const SizedBox(height: 16),
            Expanded(
              child: _isLoading
                  ? const Center(child: CircularProgressIndicator(color: AppColors.primary))
                  : isDesktop
                      ? Row(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            SizedBox(width: 320, child: _buildManifestList()),
                            const SizedBox(width: 20),
                            Expanded(child: _buildManifestDetail()),
                          ],
                        )
                      : SingleChildScrollView(
                          child: Column(
                            children: [
                              _buildManifestList(),
                              const SizedBox(height: 20),
                              if (_selectedManifest != null) _buildManifestDetail(),
                            ],
                          ),
                        ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _buildHeader() {
    return Row(
      mainAxisAlignment: MainAxisAlignment.spaceBetween,
      children: [
        Expanded(
          child: Row(
            children: [
              Container(
                padding: const EdgeInsets.all(10),
                decoration: BoxDecoration(
                  color: AppColors.primary.withValues(alpha: 0.12),
                  borderRadius: BorderRadius.circular(10),
                  border: Border.all(color: AppColors.primary.withValues(alpha: 0.3)),
                ),
                child: Icon(Icons.alt_route, color: AppColors.primary, size: 24),
              ),
              const SizedBox(width: 14),
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text('Delivery Manifests & Multi-Stop Runs', style: AppTypography.h2),
                    const SizedBox(height: 2),
                    Text(
                      'Batch dispatching, stop progression, and romaneio tracking.',
                      style: AppTypography.caption.copyWith(color: AppColors.textSecondary),
                    ),
                  ],
                ),
              ),
            ],
          ),
        ),
        IconButton(
          icon: Icon(Icons.close, color: AppColors.textSecondary, size: 20),
          onPressed: () => Navigator.of(context).pop(),
        ),
      ],
    );
  }

  Widget _buildManifestList() {
    return ListView.separated(
      itemCount: _manifests.length,
      separatorBuilder: (_, _) => const SizedBox(height: 10),
      itemBuilder: (context, idx) {
        final manifest = _manifests[idx];
        final isSelected = manifest.id == _selectedManifest?.id;

        return InkWell(
          onTap: () => setState(() => _selectedManifest = manifest),
          borderRadius: BorderRadius.circular(10),
          child: Container(
            padding: const EdgeInsets.all(14),
            decoration: BoxDecoration(
              color: isSelected ? AppColors.surfaceElevated : AppColors.surface,
              borderRadius: BorderRadius.circular(10),
              border: Border.all(
                color: isSelected ? AppColors.primary : AppColors.border,
                width: isSelected ? 1.5 : 1.0,
              ),
            ),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Row(
                  mainAxisAlignment: MainAxisAlignment.spaceBetween,
                  children: [
                    Expanded(
                      child: Text(manifest.manifestNumber, style: AppTypography.code.copyWith(fontWeight: FontWeight.bold), overflow: TextOverflow.ellipsis),
                    ),
                    const SizedBox(width: 8),
                    StatusBadge(status: manifest.status),
                  ],
                ),
                const SizedBox(height: 6),
                Text(
                  manifest.notes ?? 'Sem observações adicionais',
                  style: AppTypography.caption.copyWith(color: AppColors.textSecondary),
                  maxLines: 1,
                  overflow: TextOverflow.ellipsis,
                ),
                const SizedBox(height: 10),
                Row(
                  mainAxisAlignment: MainAxisAlignment.spaceBetween,
                  children: [
                    Text(
                      'Stops: ${manifest.completedStops}/${manifest.totalStops}',
                      style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold),
                    ),
                    Text(
                      '${(manifest.progressPercentage * 100).toInt()}%',
                      style: AppTypography.caption.copyWith(color: AppColors.primaryHover, fontWeight: FontWeight.bold),
                    ),
                  ],
                ),
                const SizedBox(height: 4),
                ClipRRect(
                  borderRadius: BorderRadius.circular(3),
                  child: LinearProgressIndicator(
                    value: manifest.progressPercentage,
                    backgroundColor: AppColors.background,
                    valueColor: const AlwaysStoppedAnimation<Color>(AppColors.primary),
                    minHeight: 4,
                  ),
                ),
              ],
            ),
          ),
        );
      },
    );
  }

  Widget _buildManifestDetail() {
    if (_selectedManifest == null) {
      return Center(
        child: Text('Select a manifest to view stops.', style: AppTypography.bodyMedium),
      );
    }

    final manifest = _selectedManifest!;

    return Container(
      padding: const EdgeInsets.all(18),
      decoration: BoxDecoration(
        color: AppColors.surfaceElevated,
        borderRadius: BorderRadius.circular(12),
        border: Border.all(color: AppColors.border),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            mainAxisAlignment: MainAxisAlignment.spaceBetween,
            children: [
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(manifest.manifestNumber, style: AppTypography.h3),
                    if (manifest.notes != null)
                      Text(manifest.notes!, style: AppTypography.caption.copyWith(color: AppColors.textSecondary)),
                  ],
                ),
              ),
              const SizedBox(width: 8),
              StatusBadge(status: manifest.status),
            ],
          ),
          const SizedBox(height: 14),
          if (manifest.status == 'Draft') ...[
            SizedBox(
              width: double.infinity,
              child: ElevatedButton.icon(
                icon: const Icon(Icons.send_outlined, size: 16),
                label: const Text('Dispatch Manifest to Fleet'),
                onPressed: () => _handleDispatch(manifest),
              ),
            ),
            const SizedBox(height: 14),
          ],
          Text('ITINERARY STOPS (${manifest.stops.length})', style: AppTypography.caption.copyWith(letterSpacing: 1.0, fontWeight: FontWeight.bold)),
          const SizedBox(height: 10),
          Expanded(
            child: ListView.separated(
              itemCount: manifest.stops.length,
              separatorBuilder: (_, _) => const SizedBox(height: 10),
              itemBuilder: (context, idx) {
                final stop = manifest.stops[idx];
                return Container(
                  padding: const EdgeInsets.all(12),
                  decoration: BoxDecoration(
                    color: AppColors.surface,
                    borderRadius: BorderRadius.circular(8),
                    border: Border.all(
                      color: stop.isCompleted ? AppColors.success.withValues(alpha: 0.4) : AppColors.border,
                    ),
                  ),
                  child: Row(
                    children: [
                      Container(
                        width: 26,
                        height: 26,
                        decoration: BoxDecoration(
                          color: stop.isCompleted ? AppColors.success : AppColors.surfaceElevated,
                          borderRadius: BorderRadius.circular(13),
                          border: Border.all(color: stop.isCompleted ? AppColors.success : AppColors.primary),
                        ),
                        alignment: Alignment.center,
                        child: stop.isCompleted
                            ? const Icon(Icons.check, size: 14, color: Colors.white)
                            : Text(stop.sequenceOrder.toString(), style: AppTypography.caption.copyWith(color: Colors.white, fontWeight: FontWeight.bold)),
                      ),
                      const SizedBox(width: 12),
                      Expanded(
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            Text(stop.recipientName ?? 'Recipient #${stop.sequenceOrder}', style: AppTypography.bodySmall.copyWith(fontWeight: FontWeight.bold)),
                            Text(stop.address ?? 'Address not specified', style: AppTypography.caption.copyWith(color: AppColors.textSecondary)),
                          ],
                        ),
                      ),
                      const SizedBox(width: 8),
                      if (!stop.isCompleted && manifest.status == 'Dispatched')
                        ElevatedButton(
                          style: ElevatedButton.styleFrom(
                            backgroundColor: AppColors.primary,
                            padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 8),
                          ),
                          onPressed: () => _handleCompleteStop(manifest, stop),
                          child: const Text('Complete Stop', style: TextStyle(fontSize: 11)),
                        )
                      else
                        StatusBadge(status: stop.isCompleted ? 'Delivered' : 'Pending'),
                    ],
                  ),
                );
              },
            ),
          ),
        ],
      ),
    );
  }
}
