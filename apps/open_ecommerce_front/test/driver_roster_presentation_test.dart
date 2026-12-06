import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/models/hr_model.dart';
import 'package:open_ecommerce_front/domains/human_resources/data/human_resources_api.dart';
import 'package:open_ecommerce_front/domains/shipping/data/shipping_api.dart';
import 'package:open_ecommerce_front/core/theme/app_colors.dart';
import 'package:open_ecommerce_front/features/rh/presentation/rh_screen.dart';

void main() {
  test(
    'missing roster data does not invent a licence, vehicle or schedule',
    () {
      final driver = _driver();
      expect(driver.vehicleModel, isEmpty);
      expect(driver.shiftType, isEmpty);
      expect(driver.scheduledStart, isEmpty);
      expect(driver.scheduledEnd, isEmpty);
      expect(driver.cnhCategory, isEmpty);
      expect(driver.cnhExpiration, isEmpty);
      expect(driver.cnhValid, isFalse);
      expect(driver.hasLicenceDetails, isFalse);
    },
  );

  testWidgets('missing licence is neutral and missing assignments are clear', (
    tester,
  ) async {
    await _showRoster(tester, _driver());
    expect(find.text('CNH not provided'), findsOneWidget);
    expect(find.text('Vehicle: Not assigned'), findsOneWidget);
    expect(find.text('Shift: Not scheduled'), findsOneWidget);
    expect(
      tester.widget<Text>(find.text('CNH not provided')).style?.color,
      AppColors.textMuted,
    );
    expect(find.textContaining('CNH Cat.'), findsNothing);
  });

  testWidgets('explicit valid licence remains green', (tester) async {
    await _showRoster(tester, _driver(licence: true));
    expect(find.text('CNH Cat. B Valid'), findsOneWidget);
    expect(
      tester.widget<Text>(find.text('CNH Cat. B Valid')).style?.color,
      AppColors.success,
    );
  });

  testWidgets('explicit invalid licence is not presented as valid', (
    tester,
  ) async {
    await _showRoster(tester, _driver(licence: false));
    expect(find.text('CNH Cat. B Not valid'), findsOneWidget);
    expect(
      tester.widget<Text>(find.text('CNH Cat. B Not valid')).style?.color,
      AppColors.error,
    );
    expect(find.text('CNH Cat. B Valid'), findsNothing);
  });
}

DriverShiftModel _driver({bool? licence}) => DriverShiftModel.fromJson({
  'id': 'synthetic-driver',
  'driverId': 'synthetic-driver',
  'driverName': 'Synthetic Driver',
  'status': 'ON_DUTY',
  if (licence != null) ...{
    'cnhCategory': 'B',
    'cnhExpiration': '2028-12-31',
    'cnhValid': licence,
  },
});

Future<void> _showRoster(WidgetTester tester, DriverShiftModel driver) async {
  tester.view.physicalSize = const Size(1440, 1000);
  tester.view.devicePixelRatio = 1;
  addTearDown(tester.view.resetPhysicalSize);
  addTearDown(tester.view.resetDevicePixelRatio);
  await tester.pumpWidget(
    MaterialApp(
      home: Scaffold(
        body: RhScreen(
          apiClient: _RosterApi(),
          shippingApi: _RosterShippingApi(driver),
        ),
      ),
    ),
  );
  await tester.pump();
  await tester.pump(const Duration(milliseconds: 350));
  await tester.tap(find.text('Fleet Driver Rosters & Shifts'));
  await tester.pump();
  await tester.pump(const Duration(milliseconds: 350));
}

class _RosterApi extends HumanResourcesApi {
  late final CollaboratorsApi _collaborators = _RosterCollaboratorsApi();
  @override
  CollaboratorsApi get collaborators => _collaborators;
  late final ContractsApi _contracts = _RosterContractsApi();
  @override
  ContractsApi get contracts => _contracts;
  late final JobApplicationsApi _applications = _RosterApplicationsApi();
  @override
  JobApplicationsApi get applications => _applications;
}

class _RosterShippingApi extends ShippingApi {
  _RosterShippingApi(this.driver);
  final DriverShiftModel driver;
  late final CouriersApi _couriers = _RosterCouriersApi(driver);
  @override
  CouriersApi get couriers => _couriers;
}

class _RosterCollaboratorsApi extends CollaboratorsApi {
  @override
  Future<List<CollaboratorModel>> getCollaborators({
    String? department,
    String? status,
  }) async => [];
}

class _RosterContractsApi extends ContractsApi {
  @override
  Future<List<ContractModel>> getContracts() async => [];
}

class _RosterApplicationsApi extends JobApplicationsApi {
  @override
  Future<List<JobApplicationModel>> getJobApplications() async => [];
}

class _RosterCouriersApi extends CouriersApi {
  _RosterCouriersApi(this.driver);
  final DriverShiftModel driver;
  @override
  Future<List<DriverShiftModel>> getDriverShifts() async => [driver];
}
