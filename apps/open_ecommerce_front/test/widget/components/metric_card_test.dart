import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/shared/components/metric_card.dart';

void main() {
  group('MetricCard Widget Tests', () {
    testWidgets('Renders title, value, and subtitle correctly', (WidgetTester tester) async {
      await tester.pumpWidget(
        const MaterialApp(
          home: Scaffold(
            body: MetricCard(
              title: 'Total Fiscal Invoices',
              value: '1,420',
              subtitle: 'Active this month',
              icon: Icons.receipt_long,
              trend: '+12.4%',
              isPositive: true,
            ),
          ),
        ),
      );

      expect(find.text('Total Fiscal Invoices'), findsOneWidget);
      expect(find.text('1,420'), findsOneWidget);
      expect(find.text('Active this month'), findsOneWidget);
      expect(find.text('+12.4%'), findsOneWidget);
      expect(find.byIcon(Icons.receipt_long), findsOneWidget);
    });
  });
}
