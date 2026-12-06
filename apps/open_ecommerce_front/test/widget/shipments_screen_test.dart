import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/theme/app_theme.dart';
import 'package:open_ecommerce_front/features/logistics/presentation/shipments_screen.dart';

void main() {
  group('ShipmentsScreen Fullscreen & 3D Twin Widget Tests', () {
    testWidgets('Renders Logistics screen and toggles into 3D Full Screen Map mode and back to Split View', (tester) async {
      tester.view.physicalSize = const Size(1920, 1080);
      tester.view.devicePixelRatio = 1.0;
      addTearDown(() => tester.view.resetPhysicalSize());

      await tester.pumpWidget(
        MaterialApp(
          theme: AppTheme.lightTheme,
          home: const Scaffold(
            body: ShipmentsScreen(),
          ),
        ),
      );

      // Pump initial render
      await tester.pump();
      await tester.pump(const Duration(milliseconds: 150));

      // Verify normal Split View header elements
      expect(find.text('Logistics & Telemetry Fleet'), findsOneWidget);
      expect(find.text('3D Full Screen Map'), findsOneWidget);
      expect(find.text('Romaneios & Manifests'), findsOneWidget);

      // Tap 3D Full Screen Map button
      await tester.tap(find.text('3D Full Screen Map'));
      await tester.pump();
      await tester.pump(const Duration(milliseconds: 150));

      // Verify full screen cockpit is now active
      expect(find.text('SP 3D SPATIAL DIGITAL TWIN COCKPIT'), findsOneWidget);
      expect(find.text('Split View'), findsOneWidget);
      expect(find.text('Verify PIN Handover'), findsNothing);

      // Tap Split View button to return
      await tester.tap(find.text('Split View'));
      await tester.pump();
      await tester.pump(const Duration(milliseconds: 150));

      // Verify returned to Split View
      expect(find.text('Logistics & Telemetry Fleet'), findsOneWidget);
      expect(find.text('3D Full Screen Map'), findsOneWidget);
    });
  });
}
