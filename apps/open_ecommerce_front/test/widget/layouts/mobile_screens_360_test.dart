import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/features/courier/presentation/courier_mobile_screen.dart';
import 'package:open_ecommerce_front/features/logistics/presentation/shipments_screen.dart';
import 'package:open_ecommerce_front/features/orders/presentation/orders_screen.dart';
import 'package:open_ecommerce_front/features/storefront/presentation/storefront_screen.dart';

void main() {
  Future<void> pumpMobileScreen(WidgetTester tester, Widget screen) async {
    tester.view.physicalSize = const Size(360, 800);
    tester.view.devicePixelRatio = 1.0;
    addTearDown(tester.view.resetPhysicalSize);

    await tester.pumpWidget(MaterialApp(home: Scaffold(body: screen)));
    await tester.pump();
    await tester.pump(const Duration(milliseconds: 150));
  }

  testWidgets('CourierMobileScreen renders cleanly at 360px mobile width', (
    WidgetTester tester,
  ) async {
    await pumpMobileScreen(tester, const CourierMobileScreen());
    expect(find.byType(CourierMobileScreen), findsOneWidget);
  });

  testWidgets('ShipmentsScreen renders cleanly at 360px mobile width', (
    WidgetTester tester,
  ) async {
    await pumpMobileScreen(tester, const ShipmentsScreen());
    expect(find.byType(ShipmentsScreen), findsOneWidget);
  });

  testWidgets('OrdersScreen renders cleanly at 360px mobile width', (
    WidgetTester tester,
  ) async {
    await pumpMobileScreen(tester, const OrdersScreen());
    expect(find.byType(OrdersScreen), findsOneWidget);
  });

  testWidgets('StorefrontScreen renders cleanly at 360px mobile width', (
    WidgetTester tester,
  ) async {
    await pumpMobileScreen(tester, const StorefrontScreen());
    expect(find.byType(StorefrontScreen), findsOneWidget);
  });
}
