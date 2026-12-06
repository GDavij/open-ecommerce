import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:intl/intl.dart';
import '../../core/models/fiscal_simulation_model.dart';
import 'package:open_ecommerce_front/domains/invoicing/data/invoicing_api.dart';
import '../../core/theme/app_colors.dart';
import '../../core/theme/app_typography.dart';

class SimulateFiscalDialog extends StatefulWidget {
  final InvoicingApi apiClient;
  final VoidCallback? onInvoiceGenerated;

  const SimulateFiscalDialog({
    super.key,
    required this.apiClient,
    this.onInvoiceGenerated,
  });

  static Future<void> show(BuildContext context, InvoicingApi apiClient, {VoidCallback? onInvoiceGenerated}) {
    return showDialog(
      context: context,
      barrierDismissible: true,
      builder: (ctx) => SimulateFiscalDialog(
        apiClient: apiClient,
        onInvoiceGenerated: onInvoiceGenerated,
      ),
    );
  }

  @override
  State<SimulateFiscalDialog> createState() => _SimulateFiscalDialogState();
}

class _SimulateFiscalDialogState extends State<SimulateFiscalDialog> {
  final NumberFormat _currencyFormat = NumberFormat.currency(locale: 'pt_BR', symbol: 'R\$');
  int _selectedPresetIndex = 0;
  bool _isLoading = false;
  String _loadingMessage = '';
  MlFiscalValidationResultModel? _validationResult;
  SimulatedFiscalInvoiceResponseModel? _simulationResult;

  late List<ShipperDeclarationModel> _shipperPresets;
  late List<ReceiverDeclarationModel> _receiverPresets;

  @override
  void initState() {
    super.initState();
    _initPresets();
  }

  void _initPresets() {
    _shipperPresets = [
      // Preset 0: SP -> RJ Interstate Electronics (Harmonious)
      ShipperDeclarationModel(
        shipperTaxId: '12.345.678/0001-95',
        companyName: 'Tech Distribuicao SP Ltda',
        originState: 'SP',
        originCity: 'São Paulo',
        originPostalCode: '01310-100',
        declaredItems: [
          DeclaredFiscalItemModel(
            productId: 'SKU-5G-01',
            productName: 'Smartphone Ultra 5G 256GB',
            ncm: '8517.13.00',
            quantity: 2,
            unitPrice: 2499.00,
            totalPrice: 4998.00,
            weightKg: 0.900,
          ),
        ],
        totalDeclaredValue: 4998.00,
        declaredGrossWeightKg: 0.900,
        declaredCfop: '6102',
      ),
      // Preset 1: SP -> SP Intrastate Tech Logistics (Harmonious)
      ShipperDeclarationModel(
        shipperTaxId: '12.345.678/0001-95',
        companyName: 'Tech Distribuicao SP Ltda',
        originState: 'SP',
        originCity: 'São Paulo',
        originPostalCode: '01310-100',
        declaredItems: [
          DeclaredFiscalItemModel(
            productId: 'SKU-SRV-01',
            productName: 'Dell PowerEdge Server R750',
            ncm: '8471.49.00',
            quantity: 1,
            unitPrice: 18500.00,
            totalPrice: 18500.00,
            weightKg: 28.500,
          ),
        ],
        totalDeclaredValue: 18500.00,
        declaredGrossWeightKg: 28.500,
        declaredCfop: '5102',
      ),
      // Preset 2: SP -> RJ Interstate Conflict Scenario (Intrastate CFOP 5102 used on Interstate route)
      ShipperDeclarationModel(
        shipperTaxId: '12.345.678/0001-95',
        companyName: 'Tech Distribuicao SP Ltda',
        originState: 'SP',
        originCity: 'São Paulo',
        originPostalCode: '01310-100',
        declaredItems: [
          DeclaredFiscalItemModel(
            productId: 'SKU-5G-01',
            productName: 'Smartphone Ultra 5G 256GB',
            ncm: '8517.13.00',
            quantity: 3,
            unitPrice: 2499.00,
            totalPrice: 7497.00,
            weightKg: 1.350,
          ),
        ],
        totalDeclaredValue: 7497.00,
        declaredGrossWeightKg: 1.350,
        declaredCfop: '5102', // Deliberate CFOP conflict: 5xxx across SP -> RJ
      ),
    ];

    _receiverPresets = [
      // Preset 0: RJ Tech Retailer
      ReceiverDeclarationModel(
        receiverTaxId: '98.765.432/0001-10',
        customerName: 'Rio Retailer e Comercio S.A.',
        destinationState: 'RJ',
        destinationCity: 'Rio de Janeiro',
        destinationPostalCode: '20040-002',
        destinationAddress: 'Av. Rio Branco, 156 - Centro',
        isFinalConsumer: false,
        isTaxContributor: true,
      ),
      // Preset 1: SP Campinas Hardware
      ReceiverDeclarationModel(
        receiverTaxId: '11.222.333/0001-44',
        customerName: 'Campinas Enterprise Solutions',
        destinationState: 'SP',
        destinationCity: 'Campinas',
        destinationPostalCode: '13010-001',
        destinationAddress: 'Rua Barão de Jaguara, 1000 - Centro',
        isFinalConsumer: true,
        isTaxContributor: true,
      ),
      // Preset 2: RJ Retailer with mismatch
      ReceiverDeclarationModel(
        receiverTaxId: '98.765.432/0001-10',
        customerName: 'Rio Retailer e Comercio S.A.',
        destinationState: 'RJ',
        destinationCity: 'Rio de Janeiro',
        destinationPostalCode: '20040-002',
        destinationAddress: 'Av. Rio Branco, 156 - Centro',
        isFinalConsumer: true,
        isTaxContributor: false,
      ),
    ];
  }

  ShipperDeclarationModel get _currentShipper => _shipperPresets[_selectedPresetIndex];
  ReceiverDeclarationModel get _currentReceiver => _receiverPresets[_selectedPresetIndex];

  Future<void> _runValidationOnly() async {
    setState(() {
      _isLoading = true;
      _loadingMessage = 'Evaluating ML Shipper-Receiver Cross-Validation & CFOP Harmony...';
      _validationResult = null;
    });

    try {
      final res = await widget.apiClient.invoices.validateShipperReceiver(_currentShipper, _currentReceiver);
      if (res == null) {
        if (mounted) setState(() => _isLoading = false);
        return;
      }
      if (mounted) {
        setState(() {
          _validationResult = res;
          _isLoading = false;
        });
      }
    } catch (_) {
      if (mounted) setState(() => _isLoading = false);
    }
  }

  Future<void> _runFullSimulation() async {
    setState(() {
      _isLoading = true;
      _loadingMessage = 'Simulating SEFAZ NF-e Generation & Calculating Interstate Taxes...';
      _simulationResult = null;
    });

    try {
      final res = await widget.apiClient.invoices.simulateFiscalGeneration(_currentShipper, _currentReceiver);
      if (res == null) {
        if (mounted) setState(() => _isLoading = false);
        return;
      }
      if (mounted) {
        setState(() {
          _simulationResult = res;
          _validationResult = res.mlValidation;
          _isLoading = false;
        });
        widget.onInvoiceGenerated?.call();
      }
    } catch (_) {
      if (mounted) setState(() => _isLoading = false);
    }
  }

  void _copyToClipboard(String text, String label) {
    Clipboard.setData(ClipboardData(text: text));
    ScaffoldMessenger.of(context).showSnackBar(
      SnackBar(
        content: Text('$label copied to clipboard!'),
        duration: const Duration(seconds: 2),
      ),
    );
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
        constraints: const BoxConstraints(maxWidth: 860, maxHeight: 900),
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
              Expanded(
                child: SingleChildScrollView(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      _buildPresetSelector(),
                      const SizedBox(height: 16),
                      _buildDeclarationsComparison(),
                      const SizedBox(height: 16),
                      _buildActionButtons(),
                      const SizedBox(height: 20),
                      if (_isLoading) _buildLoadingView(),
                      if (!_isLoading && _validationResult != null) _buildValidationResultsView(),
                      if (!_isLoading && _simulationResult != null) ...[
                        const SizedBox(height: 16),
                        _buildSimulationInvoiceView(),
                      ],
                    ],
                  ),
                ),
              ),
            ],
          ),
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
                  color: AppColors.surfaceElevated,
                  borderRadius: BorderRadius.circular(10),
                  border: Border.all(color: AppColors.border),
                ),
                child: Icon(Icons.psychology_outlined, color: AppColors.primaryHover, size: 24),
              ),
              const SizedBox(width: 14),
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text('Fiscal Intelligence & Compliance Pre-Clearance', style: AppTypography.h3),
                    const SizedBox(height: 2),
                    Text(
                      'SEFAZ NF-e Cross-Declaration Consistency & Tax Jurisdiction Engine',
                      style: AppTypography.bodySmall.copyWith(color: AppColors.textMuted),
                    ),
                  ],
                ),
              ),
            ],
          ),
        ),
        IconButton(
          onPressed: () => Navigator.of(context).pop(),
          icon: Icon(Icons.close, color: AppColors.textSecondary, size: 20),
          tooltip: 'Close',
        ),
      ],
    );
  }

  Widget _buildPresetSelector() {
    final presets = [
      'SP ➔ RJ Interstate (Harmonious)',
      'SP ➔ SP Intrastate (Harmonious)',
      'SP ➔ RJ CFOP Conflict (Anomaly)',
    ];

    return Container(
      padding: const EdgeInsets.all(14),
      decoration: BoxDecoration(
        color: AppColors.surfaceElevated,
        borderRadius: BorderRadius.circular(10),
        border: Border.all(color: AppColors.border),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            children: [
              Icon(Icons.tune_outlined, size: 16, color: AppColors.textMuted),
              const SizedBox(width: 8),
              Text(
                'Compliance Scenario Presets',
                style: AppTypography.caption.copyWith(fontWeight: FontWeight.w600, color: AppColors.textSecondary),
              ),
            ],
          ),
          const SizedBox(height: 10),
          Wrap(
            spacing: 8,
            runSpacing: 8,
            children: List.generate(presets.length, (index) {
              final isSelected = _selectedPresetIndex == index;
              return ChoiceChip(
                label: Text(
                  presets[index],
                  style: TextStyle(
                    fontSize: 12,
                    fontWeight: isSelected ? FontWeight.w600 : FontWeight.normal,
                    color: isSelected ? Colors.white : AppColors.textSecondary,
                  ),
                ),
                selected: isSelected,
                selectedColor: AppColors.primary,
                backgroundColor: AppColors.voidBackground,
                onSelected: (selected) {
                  if (selected) {
                    setState(() {
                      _selectedPresetIndex = index;
                      _validationResult = null;
                      _simulationResult = null;
                    });
                  }
                },
              );
            }),
          ),
        ],
      ),
    );
  }

  Widget _buildDeclarationsComparison() {
    final shipper = _currentShipper;
    final receiver = _currentReceiver;
    final isDesktop = MediaQuery.of(context).size.width >= 700;

    final shipperCard = _buildPartyCard(
      title: 'Shipper Declaration (Origin)',
      icon: Icons.upload_outlined,
      iconColor: AppColors.primaryHover,
      company: shipper.companyName,
      taxId: shipper.shipperTaxId,
      location: '${shipper.originCity} / ${shipper.originState} (${shipper.originPostalCode})',
      extraBadge: 'CFOP ${shipper.declaredCfop}',
      extraDetails: [
        'Items: ${shipper.declaredItems.length} | Gross Weight: ${shipper.declaredGrossWeightKg.toStringAsFixed(2)} kg',
        'Declared Value: ${_currencyFormat.format(shipper.totalDeclaredValue)}',
      ],
    );

    final receiverCard = _buildPartyCard(
      title: 'Receiver Declaration (Destination)',
      icon: Icons.download_outlined,
      iconColor: AppColors.success,
      company: receiver.customerName,
      taxId: receiver.receiverTaxId,
      location: '${receiver.destinationCity} / ${receiver.destinationState} (${receiver.destinationPostalCode})',
      extraBadge: receiver.isTaxContributor ? 'ICMS Contributor' : 'Non-Contributor',
      extraDetails: [
        'Address: ${receiver.destinationAddress}',
        'Profile: ${receiver.isFinalConsumer ? "Final Consumer (Consumidor Final)" : "Commercial Resale"}',
      ],
    );

    return isDesktop
        ? Row(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Expanded(child: shipperCard),
              const SizedBox(width: 14),
              Expanded(child: receiverCard),
            ],
          )
        : Column(
            children: [
              shipperCard,
              const SizedBox(height: 14),
              receiverCard,
            ],
          );
  }

  Widget _buildPartyCard({
    required String title,
    required IconData icon,
    required Color iconColor,
    required String company,
    required String taxId,
    required String location,
    required String extraBadge,
    required List<String> extraDetails,
  }) {
    return Container(
      padding: const EdgeInsets.all(14),
      decoration: BoxDecoration(
        color: AppColors.surfaceElevated,
        borderRadius: BorderRadius.circular(10),
        border: Border.all(color: AppColors.border),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            mainAxisAlignment: MainAxisAlignment.spaceBetween,
            children: [
              Expanded(
                child: Row(
                  children: [
                    Icon(icon, size: 16, color: iconColor),
                    const SizedBox(width: 6),
                    Flexible(
                      child: Text(
                        title,
                        style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold, color: AppColors.textPrimary),
                        overflow: TextOverflow.ellipsis,
                      ),
                    ),
                  ],
                ),
              ),
              const SizedBox(width: 8),
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 2),
                decoration: BoxDecoration(
                  color: AppColors.surfaceOverlay,
                  borderRadius: BorderRadius.circular(4),
                  border: Border.all(color: AppColors.border),
                ),
                child: Text(extraBadge, style: AppTypography.caption.copyWith(fontSize: 10, color: iconColor, fontWeight: FontWeight.bold)),
              ),
            ],
          ),
          const SizedBox(height: 10),
          Text(company, style: AppTypography.bodySmall.copyWith(fontWeight: FontWeight.w600)),
          Text('CNPJ/CPF: $taxId', style: AppTypography.caption.copyWith(color: AppColors.textMuted)),
          Text('Location: $location', style: AppTypography.caption.copyWith(color: AppColors.textMuted)),
          const SizedBox(height: 8),
          for (final detail in extraDetails)
            Text(detail, style: AppTypography.caption.copyWith(fontSize: 11, color: AppColors.textSecondary)),
        ],
      ),
    );
  }

  Widget _buildActionButtons() {
    return Row(
      children: [
        Expanded(
          child: OutlinedButton.icon(
            onPressed: _isLoading ? null : _runValidationOnly,
            icon: const Icon(Icons.checklist_rtl_outlined, size: 16),
            label: const Text('Run ML Cross-Validation'),
            style: OutlinedButton.styleFrom(
              padding: const EdgeInsets.symmetric(vertical: 14),
              side: BorderSide(color: AppColors.primary),
              foregroundColor: AppColors.primaryHover,
            ),
          ),
        ),
        const SizedBox(width: 14),
        Expanded(
          child: ElevatedButton.icon(
            onPressed: _isLoading ? null : _runFullSimulation,
            icon: const Icon(Icons.bolt_outlined, size: 16),
            label: const Text('Execute Fiscal Pre-Clearance'),
            style: ElevatedButton.styleFrom(
              backgroundColor: AppColors.primary,
              foregroundColor: Colors.white,
              padding: const EdgeInsets.symmetric(vertical: 14),
            ),
          ),
        ),
      ],
    );
  }

  Widget _buildLoadingView() {
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 24),
      child: Center(
        child: Column(
          children: [
            const CircularProgressIndicator(color: AppColors.primary),
            const SizedBox(height: 12),
            Text(_loadingMessage, style: AppTypography.bodySmall.copyWith(color: AppColors.textSecondary)),
          ],
        ),
      ),
    );
  }

  Widget _buildValidationResultsView() {
    final res = _validationResult!;
    final isConsistent = res.isValid && res.consistencyScore >= 0.85;
    final badgeColor = isConsistent
        ? AppColors.success
        : (res.consistencyScore >= 0.70 ? Colors.amber : AppColors.error);

    return Container(
      padding: const EdgeInsets.all(16),
      decoration: BoxDecoration(
        color: AppColors.surfaceElevated,
        borderRadius: BorderRadius.circular(10),
        border: Border.all(color: badgeColor.withAlpha(128)),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            mainAxisAlignment: MainAxisAlignment.spaceBetween,
            children: [
              Row(
                children: [
                  Icon(
                    isConsistent ? Icons.verified_outlined : Icons.warning_amber_rounded,
                    color: badgeColor,
                    size: 20,
                  ),
                  const SizedBox(width: 8),
                  Text('ML Consistency Analysis', style: AppTypography.h3),
                ],
              ),
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
                decoration: BoxDecoration(
                  color: badgeColor.withAlpha(30),
                  borderRadius: BorderRadius.circular(6),
                  border: Border.all(color: badgeColor),
                ),
                child: Text(
                  '${(res.consistencyScore * 100).toStringAsFixed(1)}% Match (${res.riskLevel})',
                  style: TextStyle(color: badgeColor, fontWeight: FontWeight.bold, fontSize: 12),
                ),
              ),
            ],
          ),
          const SizedBox(height: 14),
          Wrap(
            spacing: 12,
            runSpacing: 8,
            children: [
              _buildMetricChip('Interstate Route', res.isInterstate ? 'Yes (Interestadual)' : 'No (Interna)', Icons.route_outlined),
              _buildMetricChip('Recommended CFOP', res.recommendedCfop, Icons.tag),
              _buildMetricChip('NCM Taxonomy Score', '${(res.ncmClassificationScore * 100).toStringAsFixed(0)}%', Icons.category_outlined),
            ],
          ),
          if (res.discrepancyFlags.isNotEmpty) ...[
            const SizedBox(height: 12),
            Text('Discrepancies Detected:', style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold, color: AppColors.error)),
            const SizedBox(height: 4),
            for (final flag in res.discrepancyFlags)
              Padding(
                padding: const EdgeInsets.only(bottom: 4),
                child: Row(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Icon(Icons.arrow_right, size: 16, color: AppColors.error),
                    const SizedBox(width: 4),
                    Expanded(
                      child: Text(flag, style: AppTypography.caption.copyWith(color: AppColors.error)),
                    ),
                  ],
                ),
              ),
          ],
          if (res.recommendations.isNotEmpty) ...[
            const SizedBox(height: 10),
            Text('Recommendations:', style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold, color: AppColors.textPrimary)),
            const SizedBox(height: 4),
            for (final rec in res.recommendations)
              Padding(
                padding: const EdgeInsets.only(bottom: 2),
                child: Row(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Icon(Icons.check, size: 14, color: AppColors.success),
                    const SizedBox(width: 6),
                    Expanded(
                      child: Text(rec, style: AppTypography.caption.copyWith(color: AppColors.textSecondary)),
                    ),
                  ],
                ),
              ),
          ],
        ],
      ),
    );
  }

  Widget _buildMetricChip(String label, String value, IconData icon) {
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 6),
      decoration: BoxDecoration(
        color: AppColors.surfaceOverlay,
        borderRadius: BorderRadius.circular(6),
        border: Border.all(color: AppColors.border),
      ),
      child: Row(
        mainAxisSize: MainAxisSize.min,
        children: [
          Icon(icon, size: 14, color: AppColors.primaryHover),
          const SizedBox(width: 6),
          Text('$label: ', style: AppTypography.caption.copyWith(color: AppColors.textMuted)),
          Text(value, style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold, color: AppColors.textPrimary)),
        ],
      ),
    );
  }

  Widget _buildSimulationInvoiceView() {
    final sim = _simulationResult!;
    final taxes = sim.taxBreakdown;

    return Container(
      padding: const EdgeInsets.all(16),
      decoration: BoxDecoration(
        color: AppColors.surfaceElevated,
        borderRadius: BorderRadius.circular(10),
        border: Border.all(color: AppColors.success.withAlpha(128)),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            mainAxisAlignment: MainAxisAlignment.spaceBetween,
            children: [
              Row(
                children: [
                  Icon(Icons.receipt_long_outlined, color: AppColors.success, size: 20),
                  const SizedBox(width: 8),
                  Text('Simulated NF-e (Modelo 55)', style: AppTypography.h3),
                ],
              ),
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 4),
                decoration: BoxDecoration(
                  color: AppColors.success.withAlpha(30),
                  borderRadius: BorderRadius.circular(4),
                ),
                child: Text('Protocol: ${sim.sefazMockProtocol}', style: AppTypography.caption.copyWith(color: AppColors.success, fontWeight: FontWeight.bold)),
              ),
            ],
          ),
          const SizedBox(height: 12),
          // 44-digit Access Key Card
          Container(
            padding: const EdgeInsets.all(10),
            decoration: BoxDecoration(
              color: AppColors.voidBackground,
              borderRadius: BorderRadius.circular(6),
              border: Border.all(color: AppColors.border),
            ),
            child: Row(
              children: [
                Icon(Icons.key_outlined, size: 16, color: AppColors.primaryHover),
                const SizedBox(width: 8),
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text('CHAVE DE ACESSO NF-E (44 DÍGITOS MODULO 11)', style: AppTypography.caption.copyWith(fontSize: 9, letterSpacing: 1.0, color: AppColors.textMuted)),
                      const SizedBox(height: 2),
                      SelectableText(
                        sim.accessKey,
                        style: AppTypography.mono.copyWith(fontSize: 11, color: AppColors.textPrimary, letterSpacing: 0.5),
                      ),
                    ],
                  ),
                ),
                IconButton(
                  icon: Icon(Icons.copy, size: 16, color: AppColors.textSecondary),
                  tooltip: 'Copy Access Key',
                  onPressed: () => _copyToClipboard(sim.accessKey, 'Access Key'),
                ),
              ],
            ),
          ),
          const SizedBox(height: 14),
          // Tax Breakdown
          Text('Simulated Brazilian Tax Calculation (SEFAZ Engine)', style: AppTypography.bodySmall.copyWith(fontWeight: FontWeight.w600)),
          const SizedBox(height: 8),
          Container(
            padding: const EdgeInsets.all(12),
            decoration: BoxDecoration(
              color: AppColors.voidBackground,
              borderRadius: BorderRadius.circular(8),
              border: Border.all(color: AppColors.border),
            ),
            child: Column(
              children: [
                _buildSimulatedTaxRow('ICMS Base & Rate', taxes.icmsTotal, 'UF ${sim.destinationState}'),
                Divider(color: AppColors.border, height: 12),
                _buildSimulatedTaxRow('DIFAL (Partilha Interestadual)', taxes.difalTotal, '${sim.originState} ➔ ${sim.destinationState}'),
                Divider(color: AppColors.border, height: 12),
                _buildSimulatedTaxRow('PIS (1.65%)', taxes.pisTotal, 'Federal PIS/PASEP'),
                Divider(color: AppColors.border, height: 12),
                _buildSimulatedTaxRow('COFINS (7.6%)', taxes.cofinsTotal, 'Federal Seguridade'),
                Divider(color: AppColors.border, height: 12),
                Row(
                  mainAxisAlignment: MainAxisAlignment.spaceBetween,
                  children: [
                    Text('TOTAL TRIBUTOS SIMULADOS', style: AppTypography.caption.copyWith(fontWeight: FontWeight.bold, color: AppColors.primaryHover)),
                    Text(
                      _currencyFormat.format(taxes.totalTaxes),
                      style: AppTypography.mono.copyWith(fontWeight: FontWeight.bold, color: AppColors.primaryHover, fontSize: 13),
                    ),
                  ],
                ),
              ],
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildSimulatedTaxRow(String label, double amount, String info) {
    return Row(
      mainAxisAlignment: MainAxisAlignment.spaceBetween,
      children: [
        Expanded(
          child: Row(
            children: [
              Flexible(
                child: Text(
                  label,
                  style: AppTypography.caption.copyWith(color: AppColors.textSecondary),
                  overflow: TextOverflow.ellipsis,
                ),
              ),
              const SizedBox(width: 6),
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 4, vertical: 1),
                decoration: BoxDecoration(
                  color: AppColors.surfaceOverlay,
                  borderRadius: BorderRadius.circular(3),
                ),
                child: Text(info, style: AppTypography.caption.copyWith(fontSize: 9, color: AppColors.textMuted)),
              ),
            ],
          ),
        ),
        const SizedBox(width: 8),
        Text(_currencyFormat.format(amount), style: AppTypography.mono.copyWith(fontSize: 12, color: AppColors.textPrimary)),
      ],
    );
  }
}
