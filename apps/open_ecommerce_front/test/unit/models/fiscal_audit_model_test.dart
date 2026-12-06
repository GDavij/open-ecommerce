import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/models/fiscal_audit_model.dart';

void main() {
  group('FiscalAuditModel Unit Tests', () {
    test('fromJson deserializes complete audit payload correctly', () {
      final json = {
        'id': 'audit-001',
        'fiscalInvoiceId': 'inv-1001',
        'auditedAt': '2026-11-04T01:00:00Z',
        'providerName': 'AwsTextract',
        'documentType': 'NFe_DANFE',
        'accessKeyExtracted': '35261112345678000195550010000010421008251582',
        'totalAmountExtracted': 1850.00,
        'totalTaxExtracted': 504.12,
        'icmsExtracted': 222.00,
        'pisExtracted': 30.52,
        'cofinsExtracted': 140.60,
        'confidenceScore': 0.994,
        'status': 'VerifiedMatch',
        'discrepancyNotes': 'Reconciled 100%',
        'isReconciled': true,
      };

      final model = FiscalAuditModel.fromJson(json);

      expect(model.id, 'audit-001');
      expect(model.fiscalInvoiceId, 'inv-1001');
      expect(model.providerName, 'AwsTextract');
      expect(model.totalAmountExtracted, 1850.00);
      expect(model.confidenceScore, 0.994);
      expect(model.isReconciled, isTrue);
      expect(model.status, 'VerifiedMatch');
    });

    test('StandaloneDocumentAnalysisModel fromJson deserializes correctly', () {
      final json = {
        'accessKey': '35261112345678000195550010000010421008251582',
        'issuerTaxId': '12.345.678/0001-95',
        'recipientTaxId': '123.456.789-00',
        'totalAmount': 500.00,
        'icmsAmount': 60.00,
        'pisAmount': 8.25,
        'cofinsAmount': 38.00,
        'totalTaxAmount': 106.25,
        'confidenceScore': 0.985,
        'documentType': 'NFe_DANFE',
        'provider': 'AzureDocumentIntelligence',
        'isAccessKeyChecksumValid': true,
        'validationMessage': 'Authentic modulo 11 key',
      };

      final model = StandaloneDocumentAnalysisModel.fromJson(json);

      expect(model.accessKey, '35261112345678000195550010000010421008251582');
      expect(model.totalAmount, 500.00);
      expect(model.isAccessKeyChecksumValid, isTrue);
      expect(model.provider, 'AzureDocumentIntelligence');
    });
  });
}
