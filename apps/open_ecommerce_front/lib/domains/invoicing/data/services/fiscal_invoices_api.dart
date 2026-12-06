import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';
import 'package:open_ecommerce_front/core/models/invoice_model.dart';
import 'package:open_ecommerce_front/core/models/fiscal_audit_model.dart';
import 'package:open_ecommerce_front/core/models/fiscal_simulation_model.dart';

class FiscalInvoicesApi extends ApiService {
  FiscalInvoicesApi({super.transport});

  Future<List<InvoiceModel>> getInvoices() async {
    try {
      final response = await transport.get(
        Uri.parse('$baseUrl/api/invoicing/v1/FiscalInvoices'),
      );
      if (response.statusCode == 200) {
        final List<dynamic> list = jsonDecode(response.body);
        return list
            .map((e) => InvoiceModel.fromJson(e as Map<String, dynamic>))
            .toList();
      }
    } catch (_) {}
    return [];
  }

  Future<FiscalAuditModel?> auditFiscalInvoice(
    String invoiceId, {
    String? documentContent,
    String? providerName,
  }) async {
    try {
      final response = await transport.post(
        Uri.parse('$baseUrl/api/invoicing/v1/FiscalInvoices/$invoiceId/audit'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'documentContent': documentContent,
          'providerName': providerName ?? 'AwsTextract',
        }),
      );
      if (response.statusCode == 200) {
        return FiscalAuditModel.fromJson(jsonDecode(response.body));
      }
    } catch (_) {}
    return null;
  }

  Future<List<FiscalAuditModel>> getFiscalInvoiceAudits(
    String invoiceId,
  ) async {
    try {
      final response = await transport.get(
        Uri.parse('$baseUrl/api/invoicing/v1/FiscalInvoices/$invoiceId/audits'),
      );
      if (response.statusCode == 200) {
        final List<dynamic> list = jsonDecode(response.body);
        return list
            .map((e) => FiscalAuditModel.fromJson(e as Map<String, dynamic>))
            .toList();
      }
    } catch (_) {}
    return [];
  }

  Future<StandaloneDocumentAnalysisModel?> analyzeFiscalDocument(
    String documentContent, {
    String? providerName,
  }) async {
    try {
      final response = await transport.post(
        Uri.parse('$baseUrl/api/invoicing/v1/FiscalInvoices/analyze-document'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'documentContent': documentContent,
          'providerName': providerName ?? 'AwsTextract',
        }),
      );
      if (response.statusCode == 200) {
        return StandaloneDocumentAnalysisModel.fromJson(
          jsonDecode(response.body),
        );
      }
    } catch (_) {}
    return null;
  }

  Future<SimulatedFiscalInvoiceResponseModel?> simulateFiscalGeneration(
    ShipperDeclarationModel shipper,
    ReceiverDeclarationModel receiver,
  ) async {
    try {
      final response = await transport.post(
        Uri.parse(
          '$baseUrl/api/invoicing/v1/FiscalInvoices/simulate-generation',
        ),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'shipper': shipper.toJson(),
          'receiver': receiver.toJson(),
        }),
      );
      if (response.statusCode == 200) {
        return SimulatedFiscalInvoiceResponseModel.fromJson(
          jsonDecode(response.body),
        );
      }
    } catch (_) {}
    return null;
  }

  Future<MlFiscalValidationResultModel?> validateShipperReceiver(
    ShipperDeclarationModel shipper,
    ReceiverDeclarationModel receiver,
  ) async {
    try {
      final response = await transport.post(
        Uri.parse(
          '$baseUrl/api/invoicing/v1/FiscalInvoices/validate-shipper-receiver',
        ),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'shipper': shipper.toJson(),
          'receiver': receiver.toJson(),
        }),
      );
      if (response.statusCode == 200) {
        return MlFiscalValidationResultModel.fromJson(
          jsonDecode(response.body),
        );
      }
    } catch (_) {}
    return null;
  }
}
