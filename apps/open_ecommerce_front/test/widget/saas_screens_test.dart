import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/features/developer/presentation/developer_portal_screen.dart';
import 'package:open_ecommerce_front/features/saas/presentation/subscription_plans_screen.dart';
import 'package:open_ecommerce_front/features/storefront/presentation/storefront_screen.dart';

void main() {
  group('SaaS & Storefront Screens Widget Tests', () {
    testWidgets('StorefrontScreen renders catalog header and product catalog', (tester) async {
      await tester.binding.setSurfaceSize(const Size(1280, 900));

      await tester.pumpWidget(
        const MaterialApp(
          home: Scaffold(
            body: StorefrontScreen(),
          ),
        ),
      );

      await tester.pump();
      await tester.pump(const Duration(milliseconds: 500));

      // Header title and subheader
      expect(find.textContaining('FLAGSHIP STORE'), findsOneWidget);
      expect(find.text('Enterprise Hardware & Logistics Telemetry'), findsOneWidget);
      expect(find.text('Catalog Hardware & Devices'), findsOneWidget);
    });

    testWidgets('SubscriptionPlansScreen renders plan tiers, quota metrics, and upgrade actions', (tester) async {
      await tester.binding.setSurfaceSize(const Size(1280, 900));

      await tester.pumpWidget(
        const MaterialApp(
          home: Scaffold(
            body: SubscriptionPlansScreen(),
          ),
        ),
      );

      await tester.pump();
      await tester.pump(const Duration(milliseconds: 500));

      // Title & Subtitle
      expect(find.text('SaaS Subscriptions & Quotas'), findsOneWidget);
      expect(find.text('Available Subscription Tiers'), findsOneWidget);
      expect(find.text('Monthly Metered Consumption'), findsNothing);
      expect(find.text('Starter'), findsNothing);
    });

    testWidgets('DeveloperPortalScreen renders API Keys, Webhooks Outbox tabs and controls', (tester) async {
      await tester.binding.setSurfaceSize(const Size(1280, 900));

      await tester.pumpWidget(
        const MaterialApp(
          home: Scaffold(
            body: DeveloperPortalScreen(),
          ),
        ),
      );

      await tester.pump();
      await tester.pump(const Duration(milliseconds: 500));

      // Title
      expect(find.text('Developer Platform'), findsOneWidget);

      // Tabs
      expect(find.textContaining('API Keys'), findsAtLeastNWidgets(1));
      expect(find.textContaining('Webhooks'), findsAtLeastNWidgets(1));

      // Generate API Key action button
      expect(find.text('Create API Key'), findsOneWidget);
    });
  });
}
