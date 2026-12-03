import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/auth/permission_service.dart';
import 'package:open_ecommerce_front/features/orders/presentation/orders_screen.dart';
import 'package:open_ecommerce_front/features/finance/presentation/finance_hub_screen.dart';

void main() {
  setUp(() {
    final admin = UserSessionController.availableProfiles.firstWhere((p) => p.role == AppRole.administrator);
    UserSessionController.instance.switchUser(admin);
  });

  group('OrdersScreen Widget Tests', () {
    testWidgets('Renders Orders header and filter bar with search input', (tester) async {
      await tester.binding.setSurfaceSize(const Size(1280, 800));
      await tester.pumpWidget(
        const MaterialApp(
          home: Scaffold(body: OrdersScreen()),
        ),
      );

      await tester.pump();
      await tester.pump(const Duration(milliseconds: 200));

      expect(find.text('Orders & Checkout Saga'), findsOneWidget);
      expect(find.text('Wolverine Saga Choreography • Stock Reservation • Compensation Ledger'), findsOneWidget);
      expect(find.byType(TextField), findsOneWidget);
      expect(find.text('VIP (≥ R\$ 10k)'), findsOneWidget);
    });
  });

  group('FinanceHubScreen Widget Tests', () {
    testWidgets('Renders Finance Hub header, metrics cards, and 3 tabs', (tester) async {
      await tester.binding.setSurfaceSize(const Size(1280, 800));
      await tester.pumpWidget(
        const MaterialApp(
          home: Scaffold(body: FinanceHubScreen()),
        ),
      );

      await tester.pump();
      await tester.pump(const Duration(milliseconds: 200));

      expect(find.text('Finance & Stock Control'), findsOneWidget);
      expect(find.text('TOTAL 2026 BUDGET'), findsOneWidget);
      expect(find.text('COMMITTED / SPENT'), findsOneWidget);
      expect(find.text('REMAINING LIQUIDITY'), findsOneWidget);
      expect(find.text('Restock Procurement Approvals'), findsOneWidget);
      expect(find.text('Departmental Budget Allocation'), findsOneWidget);
      expect(find.text('Accounts Payable & Vendor Invoices'), findsOneWidget);
    });
  });
}
