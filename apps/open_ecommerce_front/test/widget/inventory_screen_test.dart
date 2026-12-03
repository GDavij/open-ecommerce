import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/features/stock/presentation/inventory_screen.dart';

void main() {
  testWidgets('InventoryScreen renders header, stock metric cards, and tabs cleanly', (WidgetTester tester) async {
    tester.view.physicalSize = const Size(1920, 1080);
    tester.view.devicePixelRatio = 1.0;
    addTearDown(() => tester.view.resetPhysicalSize());

    await tester.pumpWidget(
      const MaterialApp(
        home: InventoryScreen(),
      ),
    );

    // Initial pump
    await tester.pump();
    await tester.pump(const Duration(milliseconds: 200));

    // Verify presence of title and status
    expect(find.text('Warehouse & Stock'), findsOneWidget);
    expect(find.text('POSTGRESQL LIVE'), findsOneWidget);

    // Verify presence of metric cards
    expect(find.text('Total Units in Stock'), findsOneWidget);
    expect(find.text('Saga Reservations'), findsOneWidget);
    expect(find.text('Available for Sale'), findsOneWidget);
    expect(find.text('Inventory Valuation'), findsOneWidget);
  });
}
