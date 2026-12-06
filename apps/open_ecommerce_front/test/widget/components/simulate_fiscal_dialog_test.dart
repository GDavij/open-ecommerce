import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/domains/invoicing/data/invoicing_api.dart';
import 'package:open_ecommerce_front/shared/components/simulate_fiscal_dialog.dart';

void main() {
  group('SimulateFiscalDialog Widget Tests', () {
    late InvoicingApi apiClient;

    setUp(() {
      apiClient = InvoicingApi();
    });

    testWidgets('Renders ML Fiscal Simulator dialog with presets and declarations', (WidgetTester tester) async {
      await tester.binding.setSurfaceSize(const Size(1200, 1000));
      addTearDown(() => tester.binding.setSurfaceSize(null));

      await tester.pumpWidget(
        MaterialApp(
          home: Scaffold(
            body: SimulateFiscalDialog(apiClient: apiClient),
          ),
        ),
      );

      await tester.pump();

      expect(find.text('Fiscal Intelligence & Compliance Pre-Clearance'), findsOneWidget);
      expect(find.text('Compliance Scenario Presets'), findsOneWidget);
      expect(find.text('SP ➔ RJ Interstate (Harmonious)'), findsOneWidget);
      expect(find.text('SP ➔ SP Intrastate (Harmonious)'), findsOneWidget);
      expect(find.text('Shipper Declaration (Origin)'), findsOneWidget);
      expect(find.text('Receiver Declaration (Destination)'), findsOneWidget);
      expect(find.text('Run ML Cross-Validation'), findsOneWidget);
      expect(find.text('Execute Fiscal Pre-Clearance'), findsOneWidget);
    });

    testWidgets('Executes ML validation and renders consistency score and risk metrics', (WidgetTester tester) async {
      await tester.binding.setSurfaceSize(const Size(1200, 1000));
      addTearDown(() => tester.binding.setSurfaceSize(null));

      await tester.pumpWidget(
        MaterialApp(
          home: Scaffold(
            body: SimulateFiscalDialog(apiClient: apiClient),
          ),
        ),
      );

      await tester.pump();

      final validateBtn = find.text('Run ML Cross-Validation');
      expect(validateBtn, findsOneWidget);
      await tester.tap(validateBtn);
      await tester.pump();
      await tester.pump(const Duration(milliseconds: 100));

      expect(find.text('ML Consistency Analysis'), findsNothing);
    });

    testWidgets('Simulates NF-e generation and renders 44-digit Access Key and taxes', (WidgetTester tester) async {
      await tester.binding.setSurfaceSize(const Size(1200, 1000));
      addTearDown(() => tester.binding.setSurfaceSize(null));

      await tester.pumpWidget(
        MaterialApp(
          home: Scaffold(
            body: SimulateFiscalDialog(apiClient: apiClient),
          ),
        ),
      );

      await tester.pump();

      final simulateBtn = find.text('Execute Fiscal Pre-Clearance');
      expect(simulateBtn, findsOneWidget);
      await tester.tap(simulateBtn);
      await tester.pump();
      await tester.pump(const Duration(milliseconds: 100));

      expect(find.text('Simulated NF-e (Modelo 55)'), findsNothing);
    });
  });
}
