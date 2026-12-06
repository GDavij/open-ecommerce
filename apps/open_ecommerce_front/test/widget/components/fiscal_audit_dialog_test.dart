import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/models/invoice_model.dart';
import 'package:open_ecommerce_front/domains/invoicing/data/invoicing_api.dart';
import 'package:open_ecommerce_front/shared/components/fiscal_audit_dialog.dart';

void main() {
  group('FiscalAuditDialog Widget Tests', () {
    late InvoiceModel sampleInvoice;
    late InvoicingApi apiClient;

    setUp(() {
      apiClient = InvoicingApi();
      sampleInvoice = InvoiceModel(
        id: 'inv-test-1',
        orderId: 'ord-test-1',
        series: 1,
        invoiceNumber: 1042,
        accessKey: '35261112345678000195550010000010421008251582',
        status: 'Authorized',
        totalAmount: 1850.00,
        totalTaxAmount: 504.12,
        originState: 'SP',
        destinationState: 'RJ',
        customerTaxId: '123.456.789-00',
        customerName: 'Gabriel Ferreira',
        issuedAt: DateTime.now(),
        taxBreakdown: TaxBreakdownModel(
          icmsTotal: 222.00,
          pisTotal: 30.52,
          cofinsTotal: 140.60,
          difalTotal: 111.00,
          totalTaxes: 504.12,
          effectiveRate: 27.25,
        ),
      );
    });

    testWidgets('Renders AI Fiscal Document Intelligence dialog with comparison matrix', (WidgetTester tester) async {
      await tester.pumpWidget(
        MaterialApp(
          home: Scaffold(
            body: FiscalAuditDialog(
              invoice: sampleInvoice,
              apiClient: apiClient,
            ),
          ),
        ),
      );

      // Initial pump to show dialog
      await tester.pump();
      // Pump to resolve async mock audit call
      await tester.pump(const Duration(milliseconds: 100));

      expect(find.text('AI Fiscal Document Intelligence & Audit'), findsOneWidget);
      expect(find.text('RECONCILIATION VERIFIED'), findsNothing);
    });
  });
}
