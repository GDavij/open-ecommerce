import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/shared/components/status_badge.dart';

void main() {
  group('StatusBadge Widget Tests', () {
    testWidgets('Renders OUT FOR DELIVERY text with live badge style', (WidgetTester tester) async {
      await tester.pumpWidget(
        const MaterialApp(
          home: Scaffold(
            body: StatusBadge(
              status: 'OutForDelivery',
              isLivePulse: true,
            ),
          ),
        ),
      );

      expect(find.text('OUT FOR DELIVERY'), findsOneWidget);
    });

    testWidgets('Renders DELIVERED status badge', (WidgetTester tester) async {
      await tester.pumpWidget(
        const MaterialApp(
          home: Scaffold(
            body: StatusBadge(
              status: 'Delivered',
              isLivePulse: false,
            ),
          ),
        ),
      );

      expect(find.text('DELIVERED'), findsOneWidget);
    });

    testWidgets('Renders IN TRANSIT status badge', (WidgetTester tester) async {
      await tester.pumpWidget(
        const MaterialApp(
          home: Scaffold(
            body: StatusBadge(
              status: 'InTransit',
              isLivePulse: false,
            ),
          ),
        ),
      );

      expect(find.text('IN TRANSIT'), findsOneWidget);
    });
  });
}
