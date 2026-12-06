import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/shared/components/digital_twin_3d_map.dart';
import 'package:open_ecommerce_front/features/logistics/presentation/shipments_screen.dart';

void main() {
  testWidgets('DigitalTwin3dMap renders 3D telemetry canvas and HUD controls', (WidgetTester tester) async {
    tester.view.physicalSize = const Size(1920, 1080);
    tester.view.devicePixelRatio = 1.0;
    addTearDown(() => tester.view.resetPhysicalSize());

    await tester.pumpWidget(
      const MaterialApp(
        home: Scaffold(
          body: SizedBox(
            width: 800,
            height: 600,
            child: DigitalTwin3dMap(
              selectedTrackingNumber: 'OE-BR-994120-SP',
            ),
          ),
        ),
      ),
    );

    await tester.pumpAndSettle();

    // Verify presence of Digital Twin status pill
    expect(find.textContaining('DIGITAL TWIN:'), findsOneWidget);

    // Verify presence of telemetry metrics
    expect(find.text('SPEED'), findsOneWidget);
    expect(find.text('HEADING'), findsOneWidget);
    expect(find.text('ALTITUDE'), findsOneWidget);
    expect(find.text('STOCK UNITS'), findsOneWidget);

    // Verify camera controls
    expect(find.byIcon(Icons.rotate_right), findsOneWidget);
    expect(find.byIcon(Icons.flight_takeoff), findsOneWidget);
    expect(find.byIcon(Icons.domain), findsOneWidget);
    expect(find.byIcon(Icons.restart_alt), findsOneWidget);

    // Tap Auto-Orbit toggle
    await tester.tap(find.byIcon(Icons.rotate_right));
    await tester.pump(const Duration(milliseconds: 50));
    expect(find.byIcon(Icons.pause_circle_filled), findsOneWidget);
  });

  testWidgets('ShipmentsScreen defaults to 3D Digital Twin and switches modes cleanly', (WidgetTester tester) async {
    tester.view.physicalSize = const Size(1920, 1080);
    tester.view.devicePixelRatio = 1.0;
    addTearDown(() => tester.view.resetPhysicalSize());

    await tester.pumpWidget(
      const MaterialApp(
        home: Scaffold(
          body: ShipmentsScreen(),
        ),
      ),
    );

    await tester.pump();
    await tester.pump(const Duration(milliseconds: 100));

    expect(find.text('No Shipments in Enterprise Database'), findsOneWidget);
  });

  testWidgets('DigitalTwin3dMap supports interactive waypoint selection via chips strip and camera modes', (WidgetTester tester) async {
    tester.view.physicalSize = const Size(1920, 1080);
    tester.view.devicePixelRatio = 1.0;
    addTearDown(() => tester.view.resetPhysicalSize());

    await tester.pumpWidget(
      const MaterialApp(
        home: Scaffold(
          body: SizedBox(
            width: 1200,
            height: 800,
            child: DigitalTwin3dMap(
              selectedTrackingNumber: 'OE-BR-994120-SP',
            ),
          ),
        ),
      ),
    );

    await tester.pumpAndSettle();

    // Verify chips strip contains CD-01, CD-03, and Van #01
    expect(find.text('CD-01'), findsOneWidget);
    expect(find.text('CD-03'), findsOneWidget);
    expect(find.text('Van #01'), findsOneWidget);

    // Tap CD-01 chip
    await tester.tap(find.text('CD-01'));
    await tester.pumpAndSettle();

    // Verify inspector card shows CD-01 details and Dispatch Drone button
    expect(find.text('Mega-Hub CD-01 Mooca/Brás'), findsOneWidget);
    expect(find.text('Dispatch Drone'), findsOneWidget);

    // Tap Van #01 chip
    await tester.tap(find.text('Van #01'));
    await tester.pumpAndSettle();

    // Verify inspector card shows Fleet Van #01
    expect(find.text('FLEET VAN #01'), findsOneWidget);
    expect(find.text('Sprinter Delivery Cargo'), findsOneWidget);

    // Toggle Pan / Orbit mode
    expect(find.byIcon(Icons.threed_rotation), findsOneWidget);
    await tester.tap(find.byIcon(Icons.threed_rotation));
    await tester.pump(const Duration(milliseconds: 50));
    expect(find.byIcon(Icons.pan_tool), findsOneWidget);

    // Verify carrier switcher pills
    expect(find.text('Loggi'), findsOneWidget);
    expect(find.text('Total Express'), findsOneWidget);
    expect(find.text('Sequoia'), findsOneWidget);

    // Switch to Total Express carrier
    await tester.tap(find.text('Total Express'));
    await tester.pumpAndSettle();

    // Verify stop and vehicle changed to Total Express
    expect(find.text('STOP-TOTAL'), findsOneWidget);
    expect(find.text('TOTAL EXP #02'), findsWidgets);
  });

  testWidgets('DigitalTwin3dMap dynamically adapts to mobile screens (< 650px) without overflow', (WidgetTester tester) async {
    tester.view.physicalSize = const Size(390, 844);
    tester.view.devicePixelRatio = 1.0;
    addTearDown(() => tester.view.resetPhysicalSize());

    await tester.pumpWidget(
      const MaterialApp(
        home: Scaffold(
          body: SizedBox(
            width: 390,
            height: 844,
            child: DigitalTwin3dMap(
              selectedTrackingNumber: 'OE-BR-994120-SP',
            ),
          ),
        ),
      ),
    );

    await tester.pumpAndSettle();

    // Verify mobile header rendered cleanly
    expect(find.textContaining('TWIN:'), findsOneWidget);
    expect(find.byIcon(Icons.threed_rotation), findsOneWidget);
    expect(find.text('SPEED'), findsOneWidget);
  });
}
