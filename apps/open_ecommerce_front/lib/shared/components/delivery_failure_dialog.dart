import 'package:flutter/material.dart';
import '../../core/models/shipment_model.dart';
import 'package:open_ecommerce_front/domains/shipping/data/shipping_api.dart';
import '../../core/theme/app_colors.dart';
import '../../core/theme/app_typography.dart';

class DeliveryFailureDialog extends StatefulWidget {
  final ShipmentModel shipment;
  final ShippingApi apiClient;
  final VoidCallback? onFailureRecorded;

  const DeliveryFailureDialog({
    super.key,
    required this.shipment,
    required this.apiClient,
    this.onFailureRecorded,
  });

  static Future<void> show(
    BuildContext context,
    ShipmentModel shipment,
    ShippingApi apiClient, {
    VoidCallback? onFailureRecorded,
  }) {
    return showDialog(
      context: context,
      barrierDismissible: true,
      builder: (ctx) => DeliveryFailureDialog(
        shipment: shipment,
        apiClient: apiClient,
        onFailureRecorded: onFailureRecorded,
      ),
    );
  }

  @override
  State<DeliveryFailureDialog> createState() => _DeliveryFailureDialogState();
}

class _DeliveryFailureDialogState extends State<DeliveryFailureDialog> {
  String _selectedReason = 'RecipientAbsent';
  final TextEditingController _notesController = TextEditingController();
  bool _isLoading = false;
  String? _errorMessage;

  final Map<String, String> _reasonLabels = {
    'RecipientAbsent': 'Destinatário Ausente (Absent Recipient)',
    'InvalidAddress': 'Endereço Inválido / Não Localizado (Invalid Address)',
    'RefusedByRecipient': 'Mercadoria Recusada pelo Destinatário (Refused)',
    'DamagedInTransit': 'Avaria Identificada no Pacote (Damaged)',
    'SecurityRisk': 'Área com Restrição de Segurança (Security Risk)',
    'Other': 'Outra Ocorrência Operacional (Other Exception)',
  };

  @override
  void dispose() {
    _notesController.dispose();
    super.dispose();
  }

  Future<void> _submitFailure() async {
    setState(() {
      _isLoading = true;
      _errorMessage = null;
    });

    try {
      await widget.apiClient.shipments.recordDeliveryFailure(
        widget.shipment.id,
        _selectedReason,
        _notesController.text.trim().isNotEmpty ? _notesController.text.trim() : null,
      );

      if (mounted) {
        setState(() => _isLoading = false);
        widget.onFailureRecorded?.call();
        Navigator.of(context).pop();
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(
            backgroundColor: widget.shipment.deliveryAttemptsCount >= 2 ? AppColors.error : AppColors.warning,
            content: Text(
              widget.shipment.deliveryAttemptsCount >= 2
                  ? 'Delivery failed 3 times! Shipment automatically shifted to ReturnedToSender (Reverse Logistics).'
                  : 'Delivery exception recorded. Attempt count incremented (${widget.shipment.deliveryAttemptsCount + 1}/3).',
            ),
          ),
        );
      }
    } catch (e) {
      if (mounted) {
        setState(() {
          _errorMessage = e.toString();
          _isLoading = false;
        });
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    final currentAttempt = widget.shipment.deliveryAttemptsCount;
    final nextAttempt = currentAttempt + 1;
    final isCriticalFinalAttempt = nextAttempt >= 3;

    return Dialog(
      backgroundColor: AppColors.surface,
      shape: RoundedRectangleBorder(
        borderRadius: BorderRadius.circular(16),
        side: BorderSide(color: AppColors.border, width: 1),
      ),
      insetPadding: const EdgeInsets.symmetric(horizontal: 20, vertical: 24),
      child: ConstrainedBox(
        constraints: const BoxConstraints(maxWidth: 580),
        child: Padding(
          padding: const EdgeInsets.all(24.0),
          child: Column(
            mainAxisSize: MainAxisSize.min,
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              _buildHeader(),
              const SizedBox(height: 16),
              Divider(color: AppColors.border, height: 1),
              const SizedBox(height: 16),
              _buildSlaAttemptWarning(currentAttempt, nextAttempt, isCriticalFinalAttempt),
              const SizedBox(height: 16),
              _buildReasonDropdown(),
              const SizedBox(height: 16),
              _buildNotesField(),
              if (_errorMessage != null) ...[
                const SizedBox(height: 12),
                Text(_errorMessage!, style: AppTypography.caption.copyWith(color: AppColors.error)),
              ],
              const SizedBox(height: 24),
              _buildActions(isCriticalFinalAttempt),
            ],
          ),
        ),
      ),
    );
  }

  Widget _buildHeader() {
    return Row(
      children: [
        Container(
          padding: const EdgeInsets.all(10),
          decoration: BoxDecoration(
            color: AppColors.warning.withValues(alpha: 0.12),
            borderRadius: BorderRadius.circular(10),
            border: Border.all(color: AppColors.warning.withValues(alpha: 0.3)),
          ),
          child: Icon(Icons.report_problem_outlined, color: AppColors.warning, size: 24),
        ),
        const SizedBox(width: 14),
        Expanded(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text('Log Delivery Exception (Ocorrência)', style: AppTypography.h2),
              const SizedBox(height: 2),
              Text(
                'Record unsuccessful delivery attempt and trigger reverse logistics SLA.',
                style: AppTypography.caption.copyWith(color: AppColors.textSecondary),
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

  Widget _buildSlaAttemptWarning(int current, int next, bool isCritical) {
    return Container(
      padding: const EdgeInsets.all(14),
      decoration: BoxDecoration(
        color: (isCritical ? AppColors.error : AppColors.warning).withValues(alpha: 0.1),
        borderRadius: BorderRadius.circular(10),
        border: Border.all(color: (isCritical ? AppColors.error : AppColors.warning).withValues(alpha: 0.3)),
      ),
      child: Row(
        children: [
          Icon(isCritical ? Icons.assignment_return : Icons.alarm_on, color: isCritical ? AppColors.error : AppColors.warning, size: 24),
          const SizedBox(width: 12),
          Expanded(
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(
                  isCritical ? 'CRITICAL: Final Delivery Attempt (3 of 3)' : 'Delivery Attempt $next of 3',
                  style: AppTypography.bodyMedium.copyWith(fontWeight: FontWeight.bold, color: isCritical ? AppColors.error : AppColors.warning),
                ),
                const SizedBox(height: 2),
                Text(
                  isCritical
                      ? 'Submitting this failure will automatically shift parcel status to ReturnedToSender and trigger reverse logistics.'
                      : 'The courier will re-attempt delivery on the next scheduled run.',
                  style: AppTypography.caption.copyWith(color: AppColors.textSecondary),
                ),
              ],
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildReasonDropdown() {
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Text('Exception Classification Reason', style: AppTypography.bodySmall.copyWith(fontWeight: FontWeight.w600)),
        const SizedBox(height: 8),
        Container(
          padding: const EdgeInsets.symmetric(horizontal: 12),
          decoration: BoxDecoration(
            color: AppColors.background,
            borderRadius: BorderRadius.circular(8),
            border: Border.all(color: AppColors.border),
          ),
          child: DropdownButtonHideUnderline(
            child: DropdownButton<String>(
              value: _selectedReason,
              isExpanded: true,
              dropdownColor: AppColors.surfaceElevated,
              style: AppTypography.bodyMedium,
              items: _reasonLabels.entries.map((e) {
                return DropdownMenuItem<String>(
                  value: e.key,
                  child: Text(e.value),
                );
              }).toList(),
              onChanged: (val) {
                if (val != null) setState(() => _selectedReason = val);
              },
            ),
          ),
        ),
      ],
    );
  }

  Widget _buildNotesField() {
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Text('Operational Notes / Driver Feedback', style: AppTypography.bodySmall.copyWith(fontWeight: FontWeight.w600)),
        const SizedBox(height: 8),
        TextField(
          controller: _notesController,
          maxLines: 3,
          style: AppTypography.bodyMedium,
          decoration: InputDecoration(
            hintText: 'Detail why delivery could not be completed...',
            filled: true,
            fillColor: AppColors.background,
            border: OutlineInputBorder(borderRadius: BorderRadius.circular(8), borderSide: BorderSide(color: AppColors.border)),
            enabledBorder: OutlineInputBorder(borderRadius: BorderRadius.circular(8), borderSide: BorderSide(color: AppColors.border)),
            focusedBorder: OutlineInputBorder(borderRadius: BorderRadius.circular(8), borderSide: BorderSide(color: AppColors.primary)),
          ),
        ),
      ],
    );
  }

  Widget _buildActions(bool isCritical) {
    return SizedBox(
      width: double.infinity,
      child: Wrap(
        alignment: WrapAlignment.end,
        crossAxisAlignment: WrapCrossAlignment.center,
        spacing: 12,
        runSpacing: 10,
        children: [
          TextButton(
            onPressed: () => Navigator.of(context).pop(),
            child: const Text('Cancel'),
          ),
          ElevatedButton.icon(
            onPressed: _isLoading ? null : _submitFailure,
            icon: Icon(isCritical ? Icons.keyboard_return : Icons.save, size: 18),
            label: Text(isCritical ? 'Record Failure & Return to Sender' : 'Record Delivery Exception'),
            style: ElevatedButton.styleFrom(
              backgroundColor: isCritical ? AppColors.error : AppColors.warning,
              foregroundColor: Colors.white,
              padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 12),
            ),
          ),
        ],
      ),
    );
  }
}
