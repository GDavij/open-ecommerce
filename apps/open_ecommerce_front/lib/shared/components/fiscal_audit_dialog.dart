import 'package:flutter/material.dart';
import '../../core/models/invoice_model.dart';
import '../../core/models/fiscal_audit_model.dart';
import 'package:open_ecommerce_front/domains/invoicing/data/invoicing_api.dart';
import '../../core/theme/app_colors.dart';
import '../../core/theme/app_typography.dart';

class FiscalAuditDialog extends StatefulWidget {
  final InvoiceModel invoice;
  final InvoicingApi apiClient;

  const FiscalAuditDialog({
    super.key,
    required this.invoice,
    required this.apiClient,
  });

  static Future<void> show(BuildContext context, InvoiceModel invoice, InvoicingApi apiClient) {
    return showDialog(
      context: context,
      barrierDismissible: true,
      builder: (ctx) => FiscalAuditDialog(invoice: invoice, apiClient: apiClient),
    );
  }

  @override
  State<FiscalAuditDialog> createState() => _FiscalAuditDialogState();
}

class _FiscalAuditDialogState extends State<FiscalAuditDialog> {
  bool _isLoading = false;
  FiscalAuditModel? _auditResult;
  String _selectedProvider = 'QwenVision';

  @override
  void initState() {
    super.initState();
    _loadExistingOrSimulate();
  }

  Future<void> _loadExistingOrSimulate() async {
    setState(() => _isLoading = true);
    try {
      final result = await widget.apiClient.invoices.auditFiscalInvoice(
        widget.invoice.id,
        providerName: _selectedProvider,
      );
      if (result == null) {
        if (mounted) setState(() => _isLoading = false);
        return;
      }
      if (mounted) {
        setState(() {
          _auditResult = result;
          _isLoading = false;
        });
      }
    } catch (_) {
      if (mounted) setState(() => _isLoading = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Dialog(
      backgroundColor: AppColors.surface,
      shape: RoundedRectangleBorder(
        borderRadius: BorderRadius.circular(16),
        side: BorderSide(color: AppColors.border, width: 1),
      ),
      insetPadding: const EdgeInsets.symmetric(horizontal: 20, vertical: 24),
      child: ConstrainedBox(
        constraints: const BoxConstraints(maxWidth: 720, maxHeight: 850),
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
              if (_isLoading)
                Padding(
                  padding: const EdgeInsets.symmetric(vertical: 48),
                  child: Center(
                    child: Column(
                      mainAxisSize: MainAxisSize.min,
                      children: [
                        CircularProgressIndicator(color: AppColors.success),
                        const SizedBox(height: 16),
                        Text(
                          'Executing AI Intelligent Document Processing & SEFAZ Checksum...',
                          style: TextStyle(color: AppColors.textSecondary, fontSize: 13),
                        ),
                      ],
                    ),
                  ),
                )
              else if (_auditResult != null)
                Expanded(
                  child: SingleChildScrollView(
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        _buildIntelligenceBanner(),
                        const SizedBox(height: 20),
                        _buildComparisonTable(),
                        const SizedBox(height: 20),
                        _buildAuditNotes(),
                      ],
                    ),
                  ),
                )
              else
                Center(child: Text('No audit results available', style: TextStyle(color: AppColors.textMuted))),
              const SizedBox(height: 16),
              Divider(color: AppColors.border, height: 1),
              const SizedBox(height: 16),
              _buildActions(),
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
            color: AppColors.successBg,
            borderRadius: BorderRadius.circular(10),
            border: Border.all(color: AppColors.successBorder),
          ),
          child: Icon(Icons.auto_awesome, color: AppColors.success, size: 24),
        ),
        const SizedBox(width: 14),
        Expanded(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text(
                'AI Fiscal Document Intelligence & Audit',
                style: AppTypography.h3,
              ),
              const SizedBox(height: 2),
              Text(
                'NF-e #${widget.invoice.invoiceNumber} • Series ${widget.invoice.series} • AWS Textract / Azure Seam',
                style: TextStyle(color: AppColors.textSecondary, fontSize: 12),
              ),
            ],
          ),
        ),
        IconButton(
          onPressed: () => Navigator.of(context).pop(),
          icon: Icon(Icons.close, color: AppColors.textMuted),
        ),
      ],
    );
  }

  Widget _buildIntelligenceBanner() {
    final audit = _auditResult!;
    final confidencePct = (audit.confidenceScore * 100).toStringAsFixed(1);

    return Container(
      padding: const EdgeInsets.all(16),
      decoration: BoxDecoration(
        color: AppColors.surfaceElevated,
        borderRadius: BorderRadius.circular(12),
        border: Border.all(
          color: audit.isReconciled ? AppColors.successBorder : AppColors.warningBorder,
        ),
      ),
      child: Wrap(
        spacing: 16,
        runSpacing: 12,
        alignment: WrapAlignment.spaceBetween,
        crossAxisAlignment: WrapCrossAlignment.center,
        children: [
          Row(
            mainAxisSize: MainAxisSize.min,
            children: [
              Icon(
                audit.isReconciled ? Icons.verified_user : Icons.warning_amber,
                color: audit.isReconciled ? AppColors.success : AppColors.warning,
                size: 20,
              ),
              const SizedBox(width: 8),
              Text(
                audit.isReconciled ? 'RECONCILIATION VERIFIED' : 'DISCREPANCY FLAGGED',
                style: TextStyle(
                  color: audit.isReconciled ? AppColors.success : AppColors.warning,
                  fontWeight: FontWeight.bold,
                  fontSize: 13,
                  letterSpacing: 0.5,
                ),
              ),
            ],
          ),
          Row(
            mainAxisSize: MainAxisSize.min,
            children: [
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
                decoration: BoxDecoration(
                  color: AppColors.background,
                  borderRadius: BorderRadius.circular(6),
                  border: Border.all(color: AppColors.border),
                ),
                child: Text(
                  'Provider: ${audit.providerName}',
                  style: TextStyle(color: AppColors.textSecondary, fontSize: 11),
                ),
              ),
              const SizedBox(width: 8),
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
                decoration: BoxDecoration(
                  color: AppColors.successBg,
                  borderRadius: BorderRadius.circular(6),
                ),
                child: Text(
                  'AI Confidence: $confidencePct%',
                  style: TextStyle(color: AppColors.success, fontSize: 11, fontWeight: FontWeight.w600),
                ),
              ),
            ],
          ),
        ],
      ),
    );
  }

  Widget _buildComparisonTable() {
    final audit = _auditResult!;
    final invoice = widget.invoice;

    return Container(
      decoration: BoxDecoration(
        color: AppColors.background,
        borderRadius: BorderRadius.circular(12),
        border: Border.all(color: AppColors.border),
      ),
      child: Column(
        children: [
          Container(
            padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 10),
            decoration: BoxDecoration(
              border: Border(bottom: BorderSide(color: AppColors.border)),
            ),
            child: Row(
              children: [
                Expanded(flex: 3, child: Text('FISCAL FIELD', style: TextStyle(color: AppColors.textMuted, fontSize: 11, fontWeight: FontWeight.bold))),
                Expanded(flex: 3, child: Text('AI OCR EXTRACTED', style: TextStyle(color: AppColors.textMuted, fontSize: 11, fontWeight: FontWeight.bold))),
                Expanded(flex: 3, child: Text('SEFAZ REGISTERED', style: TextStyle(color: AppColors.textMuted, fontSize: 11, fontWeight: FontWeight.bold))),
                Expanded(flex: 2, child: Text('MATCH', textAlign: TextAlign.right, style: TextStyle(color: AppColors.textMuted, fontSize: 11, fontWeight: FontWeight.bold))),
              ],
            ),
          ),
          _buildRow('Chave NF-e (Modulo 11)', '${audit.accessKeyExtracted.substring(0, 12)}...', '${invoice.accessKey.substring(0, 12)}...', audit.accessKeyExtracted == invoice.accessKey),
          _buildRow('Valor Total (Total Amount)', 'R\$ ${audit.totalAmountExtracted.toStringAsFixed(2)}', 'R\$ ${invoice.totalAmount.toStringAsFixed(2)}', (audit.totalAmountExtracted - invoice.totalAmount).abs() < 0.05),
          _buildRow('ICMS Imposto', 'R\$ ${audit.icmsExtracted.toStringAsFixed(2)}', 'R\$ ${invoice.taxBreakdown.icmsTotal.toStringAsFixed(2)}', (audit.icmsExtracted - invoice.taxBreakdown.icmsTotal).abs() < 0.05),
          _buildRow('PIS Imposto', 'R\$ ${audit.pisExtracted.toStringAsFixed(2)}', 'R\$ ${invoice.taxBreakdown.pisTotal.toStringAsFixed(2)}', (audit.pisExtracted - invoice.taxBreakdown.pisTotal).abs() < 0.05),
          _buildRow('COFINS Imposto', 'R\$ ${audit.cofinsExtracted.toStringAsFixed(2)}', 'R\$ ${invoice.taxBreakdown.cofinsTotal.toStringAsFixed(2)}', (audit.cofinsExtracted - invoice.taxBreakdown.cofinsTotal).abs() < 0.05),
        ],
      ),
    );
  }

  Widget _buildRow(String label, String extracted, String sefaz, bool isMatch) {
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 12),
      decoration: BoxDecoration(
        border: Border(bottom: BorderSide(color: AppColors.border, width: 0.5)),
      ),
      child: Row(
        children: [
          Expanded(flex: 3, child: Text(label, style: TextStyle(color: AppColors.textPrimary, fontSize: 12, fontWeight: FontWeight.w500))),
          Expanded(flex: 3, child: Text(extracted, style: TextStyle(color: AppColors.textSecondary, fontSize: 12, fontFamily: 'monospace'))),
          Expanded(flex: 3, child: Text(sefaz, style: TextStyle(color: AppColors.textSecondary, fontSize: 12, fontFamily: 'monospace'))),
          Expanded(
            flex: 2,
            child: Align(
              alignment: Alignment.centerRight,
              child: Icon(
                isMatch ? Icons.check_circle : Icons.cancel,
                color: isMatch ? AppColors.success : AppColors.error,
                size: 16,
              ),
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildAuditNotes() {
    final audit = _auditResult!;

    return Container(
      padding: const EdgeInsets.all(14),
      decoration: BoxDecoration(
        color: AppColors.surfaceElevated,
        borderRadius: BorderRadius.circular(10),
        border: Border.all(color: AppColors.border),
      ),
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Icon(Icons.info_outline, color: AppColors.info, size: 18),
          const SizedBox(width: 10),
          Expanded(
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text('Audit Ledger Trail', style: TextStyle(color: AppColors.textPrimary, fontSize: 12, fontWeight: FontWeight.bold)),
                const SizedBox(height: 4),
                Text(
                  audit.discrepancyNotes ?? 'All fiscal tax bounds authenticated against SEFAZ electronic ledger.',
                  style: TextStyle(color: AppColors.textSecondary, fontSize: 12),
                ),
              ],
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildActions() {
    return Wrap(
      alignment: WrapAlignment.spaceBetween,
      runSpacing: 12,
      crossAxisAlignment: WrapCrossAlignment.center,
      children: [
        Row(
          mainAxisSize: MainAxisSize.min,
          children: [
            Text('AI Engine: ', style: TextStyle(color: AppColors.textMuted, fontSize: 12)),
            DropdownButton<String>(
              value: _selectedProvider,
              dropdownColor: AppColors.surface,
              style: TextStyle(color: AppColors.textPrimary, fontSize: 12),
              underline: const SizedBox(),
              items: const [
                DropdownMenuItem(value: 'QwenVision', child: Text('Qwen 2.5-VL (Local Vision)')),
                DropdownMenuItem(value: 'LocalTesseract', child: Text('Tesseract 5.5 (Arch Local)')),
                DropdownMenuItem(value: 'AwsTextract', child: Text('AWS Textract (Cloud)')),
                DropdownMenuItem(value: 'AzureDocumentIntelligence', child: Text('Azure Doc Intelligence')),
              ],
              onChanged: (val) {
                if (val != null) {
                  setState(() => _selectedProvider = val);
                  _loadExistingOrSimulate();
                }
              },
            ),
          ],
        ),
        Row(
          mainAxisSize: MainAxisSize.min,
          children: [
            OutlinedButton.icon(
              onPressed: _isLoading ? null : _loadExistingOrSimulate,
              icon: const Icon(Icons.refresh, size: 16),
              label: const Text('Re-run Scan'),
              style: OutlinedButton.styleFrom(
                foregroundColor: AppColors.textSecondary,
                side: BorderSide(color: AppColors.border),
              ),
            ),
            const SizedBox(width: 12),
            ElevatedButton(
              onPressed: () => Navigator.of(context).pop(),
              style: ElevatedButton.styleFrom(
                backgroundColor: AppColors.success,
                foregroundColor: AppColors.background,
              ),
              child: const Text('Certify & Close'),
            ),
          ],
        ),
      ],
    );
  }
}
