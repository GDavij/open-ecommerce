import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/main.dart';

void main() {
  testWidgets('Open Ecommerce app smoke test', (WidgetTester tester) async {
    await tester.pumpWidget(const OpenEcommerceApp());
    expect(find.byType(OpenEcommerceApp), findsOneWidget);
  });
}
