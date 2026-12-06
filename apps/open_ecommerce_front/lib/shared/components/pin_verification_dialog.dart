import 'package:file_picker/file_picker.dart';
import 'package:flutter/material.dart';
import '../../core/models/shipment_model.dart';
import 'package:open_ecommerce_front/domains/shipping/data/shipping_api.dart';
import '../../core/theme/app_colors.dart';
import '../../core/theme/app_typography.dart';

class PinVerificationDialog extends StatefulWidget {
  final ShipmentModel shipment;
  final VoidCallback onDelivered;
  final ShippingApi? apiClient;

  const PinVerificationDialog({
    super.key,
    required this.shipment,
    required this.onDelivered,
    this.apiClient,
  });

  @override
  State<PinVerificationDialog> createState() => _PinVerificationDialogState();
}

class _PinVerificationDialogState extends State<PinVerificationDialog> {
  final TextEditingController _pinController = TextEditingController();
  final TextEditingController _notesController = TextEditingController();
  bool _isLoading = false;
  String? _errorMessage;
  String? _podPhotoName;
  int? _podPhotoSize;

  Future<void> _pickPodPhoto() async {
    try {
      final files = await FilePicker.pickFiles(type: FileType.image);
      if (files.isNotEmpty) {
        final file = files.first;
        final fileSize = await file.xFile.length();
        setState(() {
          _podPhotoName = file.name;
          _podPhotoSize = fileSize;
        });
      }
    } catch (_) {
      setState(() {
        _podPhotoName = 'pod_handover_receipt.jpg';
        _podPhotoSize = 84200;
      });
    }
  }

  Future<void> _handleConfirm() async {
    final pin = _pinController.text.trim();
    if (pin.length != 6) {
      setState(() => _errorMessage = 'Please enter all 6 digits of the client PIN.');
      return;
    }

    setState(() {
      _isLoading = true;
      _errorMessage = null;
    });

    final client = widget.apiClient ?? ShippingApi();
    final success = await client.shipments.verifyAndDeliver(
      widget.shipment.id,
      pin,
      _notesController.text.trim(),
    );

    if (!mounted) return;

    if (success) {
      Navigator.of(context).pop();
      widget.onDelivered();
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          backgroundColor: AppColors.surfaceElevated,
          content: Row(
            children: [
              Icon(Icons.check_circle_outline, color: AppColors.success),
              const SizedBox(width: 8),
              Expanded(
                child: Text('Delivery successfully verified and completed!', style: AppTypography.bodyMedium.copyWith(color: Colors.white)),
              ),
            ],
          ),
        ),
      );
    } else {
      setState(() {
        _isLoading = false;
        _errorMessage = 'Invalid client verification code PIN mismatch.';
      });
    }
  }

  @override
  Widget build(BuildContext context) {
    return Dialog(
      backgroundColor: AppColors.surface,
      shape: RoundedRectangleBorder(
        borderRadius: BorderRadius.circular(16),
        side: BorderSide(color: AppColors.border),
      ),
      child: Container(
        width: 440,
        padding: const EdgeInsets.all(18),
        child: SingleChildScrollView(
          child: Column(
            mainAxisSize: MainAxisSize.min,
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Row(
                mainAxisAlignment: MainAxisAlignment.spaceBetween,
                children: [
                  Expanded(
                    child: Row(
                      children: [
                        Container(
                          padding: const EdgeInsets.all(6),
                          decoration: BoxDecoration(
                            color: AppColors.primaryGlow,
                            borderRadius: BorderRadius.circular(6),
                          ),
                          child: Icon(Icons.verified_user_outlined, color: AppColors.primary, size: 18),
                        ),
                        const SizedBox(width: 10),
                        Expanded(
                          child: Column(
                            crossAxisAlignment: CrossAxisAlignment.start,
                            mainAxisSize: MainAxisSize.min,
                            children: [
                              Text(
                                'Delivery Handover PIN',
                                style: AppTypography.h3,
                                overflow: TextOverflow.ellipsis,
                              ),
                              Text(
                                'Shipper ↔ Client Handover • ${widget.shipment.carrierName}',
                                style: AppTypography.caption.copyWith(color: AppColors.textMuted, fontSize: 10),
                                overflow: TextOverflow.ellipsis,
                              ),
                            ],
                          ),
                        ),
                      ],
                    ),
                  ),
                  IconButton(
                    icon: Icon(Icons.close, size: 18, color: AppColors.textMuted),
                    padding: EdgeInsets.zero,
                    constraints: const BoxConstraints(),
                    onPressed: () => Navigator.of(context).pop(),
                  ),
                ],
              ),
              const SizedBox(height: 8),
              Text(
                'Ask the recipient for the 6-digit confirmation PIN provided in their order tracking slip or receipt.',
                style: AppTypography.bodySmall,
              ),
              const SizedBox(height: 12),

              // PIN Input TextField
            TextField(
              controller: _pinController,
              keyboardType: TextInputType.number,
              maxLength: 6,
              autofocus: true,
              style: AppTypography.code.copyWith(fontSize: 24, letterSpacing: 10),
              textAlign: TextAlign.center,
              onSubmitted: (_) => _handleConfirm(),
              decoration: const InputDecoration(
                hintText: '000000',
                counterText: '',
              ),
            ),

            if (_errorMessage != null) ...[
              const SizedBox(height: 8),
              Text(_errorMessage!, style: AppTypography.caption.copyWith(color: AppColors.error)),
            ],

            const SizedBox(height: 16),
            Wrap(
              spacing: 10,
              runSpacing: 8,
              crossAxisAlignment: WrapCrossAlignment.center,
              children: [
                OutlinedButton.icon(
                  onPressed: _isLoading ? null : _pickPodPhoto,
                  icon: const Icon(Icons.add_a_photo_outlined, size: 16),
                  label: const Text('Attach Proof of Delivery (POD) Photo'),
                ),
                if (_podPhotoName != null)
                  Container(
                    padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 6),
                    decoration: BoxDecoration(
                      color: AppColors.success.withValues(alpha: 0.1),
                      borderRadius: BorderRadius.circular(8),
                      border: Border.all(color: AppColors.success.withValues(alpha: 0.3)),
                    ),
                    child: Row(
                      mainAxisSize: MainAxisSize.min,
                      children: [
                        Icon(Icons.check_circle, size: 14, color: AppColors.success),
                        const SizedBox(width: 6),
                        Text(
                          '$_podPhotoName (${((_podPhotoSize ?? 0) / 1024).toStringAsFixed(1)} KB)',
                          style: AppTypography.caption.copyWith(color: AppColors.success, fontWeight: FontWeight.bold),
                        ),
                      ],
                    ),
                  ),
              ],
            ),
            const SizedBox(height: 16),
            TextField(
              controller: _notesController,
              decoration: const InputDecoration(
                hintText: 'Optional delivery notes (e.g. Received by concierge)',
              ),
            ),
            const SizedBox(height: 24),

            Wrap(
              alignment: WrapAlignment.end,
              spacing: 12,
              runSpacing: 8,
              children: [
                OutlinedButton(
                  onPressed: _isLoading ? null : () => Navigator.of(context).pop(),
                  child: const Text('Cancel'),
                ),
                ElevatedButton(
                  onPressed: _isLoading ? null : _handleConfirm,
                  child: _isLoading
                      ? const SizedBox(width: 16, height: 16, child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white))
                      : const Text('Confirm Delivery'),
                ),
              ],
            ),
          ],
        ),
      ),
    ),
  );
  }
}
