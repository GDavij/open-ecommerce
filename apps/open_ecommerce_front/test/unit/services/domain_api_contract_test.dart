import 'dart:convert';

import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:open_ecommerce_front/core/auth/account_session_controller.dart';
import 'package:open_ecommerce_front/core/auth/permission_service.dart';
import 'package:open_ecommerce_front/core/network/api_transport.dart';
import 'package:open_ecommerce_front/domains/administration/data/administration_api.dart';
import 'package:open_ecommerce_front/domains/audit/data/audit_api.dart';
import 'package:open_ecommerce_front/domains/dashboard/data/dashboard_api.dart';
import 'package:open_ecommerce_front/domains/developer/data/developer_api.dart';
import 'package:open_ecommerce_front/domains/finance/data/finance_api.dart';
import 'package:open_ecommerce_front/domains/human_resources/data/human_resources_api.dart';
import 'package:open_ecommerce_front/domains/invoicing/data/invoicing_api.dart';
import 'package:open_ecommerce_front/domains/ordering/data/ordering_api.dart';
import 'package:open_ecommerce_front/domains/saas/data/saas_api.dart';
import 'package:open_ecommerce_front/domains/shipping/data/shipping_api.dart';
import 'package:open_ecommerce_front/domains/stock/data/stock_api.dart';
import 'package:open_ecommerce_front/domains/storefront/data/storefront_api.dart';

import '../../support/account_fixtures.dart';

void main() {
  late FakeAccountAuth auth;
  late AccountSessionController session;

  setUp(() async {
    auth = FakeAccountAuth()..token = 'synthetic-account-token';
    session = AccountSessionController(
      auth: auth,
      client: MockClient(
        (_) async => http.Response(jsonEncode(accountBody()), 200),
      ),
    );
    await session.initialize();
  });

  tearDown(() async {
    session.dispose();
    await auth.ended.close();
    UserSessionController.instance.clearAccount();
  });

  ApiTransport transport(
    Future<http.Response> Function(http.Request) handler,
  ) => ApiTransport(
    baseUrl: 'https://api.example.invalid',
    session: session,
    client: MockClient(handler),
  );

  final reads = <(String, String, Future<Object?> Function(ApiTransport))>[
    (
      'administration',
      '/api/system/v1/Tenants',
      (t) => AdministrationApi(transport: t).tenants.getTenants(),
    ),
    (
      'shipping',
      '/api/shipping/v1/Shipments',
      (t) => ShippingApi(transport: t).shipments.getShipments(),
    ),
    (
      'human resources',
      '/api/showcase/v1/staff',
      (t) => HumanResourcesApi(transport: t).collaborators.getCollaborators(),
    ),
    (
      'invoicing',
      '/api/invoicing/v1/FiscalInvoices',
      (t) => InvoicingApi(transport: t).invoices.getInvoices(),
    ),
    (
      'ordering',
      '/api/ordering/v1/Orders',
      (t) => OrderingApi(transport: t).orders.getOrders(),
    ),
    (
      'finance',
      '/api/finance/v1/FinanceBudgets',
      (t) => FinanceApi(transport: t).budgets.getDepartmentBudgets(),
    ),
    (
      'stock',
      '/api/showcase/v1/restock-orders',
      (t) => StockApi(transport: t).restockOrders.getRestockOrders(),
    ),
    (
      'developer',
      '/api/developer/v1/ApiKeys',
      (t) => DeveloperApi(transport: t).apiKeys.getApiKeys(),
    ),
    (
      'SaaS',
      '/api/saas/v1/Subscriptions/plans',
      (t) => SaasApi(transport: t).subscriptions.getSaasPlans(),
    ),
    (
      'audit',
      '/api/audit/v1/AuditLogs',
      (t) => AuditApi(transport: t).logs.getAuditLogs(),
    ),
  ];

  for (final (name, path, send) in reads) {
    test(
      '$name uses its original resource route and the verified account token',
      () async {
        var requests = 0;
        final apiTransport = transport((request) async {
          requests++;
          expect(request.method, 'GET');
          expect(request.url.origin, 'https://api.example.invalid');
          expect(request.url.path, path);
          expect(
            request.headers['Authorization'],
            'Bearer synthetic-account-token',
          );
          if (name == 'audit') {
            expect(request.url.queryParameters, {
              'page': '1',
              'pageSize': '50',
            });
            return http.Response('{"page":[]}', 200);
          }
          return http.Response('[]', 200);
        });
        expect(await send(apiTransport), isEmpty);
        expect(requests, 1);
      },
    );
  }

  test('dashboard retains its aggregate read endpoint', () async {
    final api = DashboardApi(
      transport: transport((request) async {
        expect(request.method, 'GET');
        expect(request.url.path, '/api/dashboard/v1/Overview');
        return http.Response('{"shipments":7}', 200);
      }),
    );
    expect(await api.overview.getExecutiveOverview(), {'shipments': 7});
  });

  test('storefront quote retains its POST and units', () async {
    final api = StorefrontApi(
      transport: transport((request) async {
        expect(request.method, 'POST');
        expect(request.url.path, '/api/storefront/v1/ShippingQuote');
        expect(jsonDecode(request.body), {
          'destinationCep': '14400000',
          'destinationState': 'SP',
          'totalWeightKg': 2.5,
          'totalDeclaredValueBrl': 90,
        });
        return http.Response('[]', 200);
      }),
    );
    expect(
      await api.quotes.calculateShippingQuotes('14400000', 'SP', 2.5, 90),
      isEmpty,
    );
  });

  test(
    'shipping waypoint preserves latitude/longitude, speed and heading',
    () async {
      final api = ShippingApi(
        transport: transport((request) async {
          expect(request.method, 'POST');
          expect(
            request.url.path,
            '/api/shipping/v1/Shipments/fixture-shipment/waypoints',
          );
          expect(
            request.headers['content-type'],
            startsWith('application/json'),
          );
          expect(jsonDecode(request.body), {
            'shipmentId': 'fixture-shipment',
            'latitude': -20.538611,
            'longitude': -47.400833,
            'speed': 4.5,
            'heading': 180,
          });
          return http.Response('{}', 200);
        }),
      );
      expect(
        await api.shipments.recordWaypoint(
          shipmentId: 'fixture-shipment',
          latitude: -20.538611,
          longitude: -47.400833,
          speed: 4.5,
          heading: 180,
        ),
        isTrue,
      );
    },
  );

  test(
    'driver creation stays with HR and preserves the employment contract',
    () async {
      final api = HumanResourcesApi(
        transport: transport((request) async {
          expect(request.method, 'POST');
          expect(request.url.path, '/api/human-resources/v1/Collaborators');
          final body = jsonDecode(request.body) as Map<String, dynamic>;
          expect(body['firstName'], 'Synthetic');
          expect(body['lastName'], 'Driver');
          expect(body['role'], 'Driver');
          expect(body['email'], 'driver@example.invalid');
          expect(body['socialLinks'], isEmpty);
          final contract =
              (body['contracts'] as List).single as Map<String, dynamic>;
          expect(contract['name'], 'Driver');
          expect(contract['monthlySalary'], 2500);
          expect(
            DateTime.parse(contract['endDate'])
                .isAfter(DateTime.parse(contract['startDate'])),
            isTrue,
          );
          return http.Response('{}', 201);
        }),
      );
      expect(
        await api.collaborators.createDriver(
          firstName: 'Synthetic',
          lastName: 'Driver',
          email: 'driver@example.invalid',
          phone: '00000000000',
          age: 30,
          password: 'synthetic-fixture-value',
          monthlySalary: 2500,
        ),
        isTrue,
      );
    },
  );

  test('courier activity stays in Shipping and retains false values', () async {
    final api = ShippingApi(
      transport: transport((request) async {
        expect(
          request.url.path,
          '/api/showcase/v1/couriers/fixture-courier/active',
        );
        expect(request.method, 'POST');
        expect(jsonDecode(request.body), {'active': false});
        return http.Response('{}', 200);
      }),
    );
    expect(
      await api.couriers.setCourierActive('fixture-courier', false),
      isTrue,
    );
  });

  test(
    'finance authorization retains the request identity and rejected status',
    () async {
      final api = FinanceApi(
        transport: transport((request) async {
          expect(request.method, 'POST');
          expect(
            request.url.path,
            '/api/finance/v1/FinanceAuthorizations/restock-1/approve',
          );
          expect(jsonDecode(request.body), {
            'restockOrderId': 'restock-1',
            'authorizerId': 'finance-1',
            'notes': 'Synthetic review',
          });
          return http.Response('{}', 403);
        }),
      );
      expect(
        await api.authorizations.approveRestockOrder(
          'restock-1',
          'finance-1',
          'Synthetic review',
        ),
        isFalse,
      );
    },
  );

  test('ordering cancellation preserves explicit customer ownership', () async {
    final api = OrderingApi(
      transport: transport((request) async {
        expect(request.method, 'POST');
        expect(request.url.path, '/api/ordering/v1/Orders/order-1/cancel');
        expect(jsonDecode(request.body), {
          'orderId': 'order-1',
          'customerId': 'customer-1',
          'reason': 'Customer requested cancellation',
        });
        return http.Response('{}', 200);
      }),
    );
    expect(
      await api.orders.cancelOrder('order-1', null, customerId: 'customer-1'),
      isTrue,
    );
  });

  test('developer API key revocation retains DELETE', () async {
    final api = DeveloperApi(
      transport: transport((request) async {
        expect(request.method, 'DELETE');
        expect(request.url.path, '/api/developer/v1/ApiKeys/key-1');
        return http.Response('{}', 200);
      }),
    );
    expect(await api.apiKeys.revokeApiKey('key-1'), isTrue);
  });

  test('stock requisition preserves structured server rejection', () async {
    final api = StockApi(
      transport: transport((request) async {
        expect(request.method, 'POST');
        expect(request.url.path, '/api/showcase/v1/restock-orders');
        expect((jsonDecode(request.body) as Map)['estimatedAmount'], 125);
        return http.Response('{"message":"Requisition rejected"}', 400);
      }),
    );
    expect(
      await api.restockOrders.createRestockOrderRequisition(
        supplierName: 'Synthetic Supplier',
        supplierCnpj: '00000000000000',
        estimatedAmount: 125,
        justification: 'Fixture',
        totalItems: 2,
        state: 'SP',
        zipCode: '14400000',
        neighbourhood: 'Fixture',
        street: 'Fixture',
      ),
      {'success': false, 'message': 'Requisition rejected'},
    );
  });

  test('domain resources share the injected transport and stop sending after logout', () async {
    var requests = 0;
    final shared = transport((request) async {
      requests++;
      expect(
        request.headers['Authorization'],
        'Bearer synthetic-account-token',
      );
      return http.Response('[]', 200);
    });
    final shipping = ShippingApi(transport: shared);
    final finance = FinanceApi(transport: shared);
    expect(
      identical(shipping.shipments.transport, shipping.manifests.transport),
      isTrue,
    );
    expect(
      identical(shipping.shipments.transport, finance.budgets.transport),
      isTrue,
    );
    await shipping.shipments.getShipments();
    await finance.budgets.getDepartmentBudgets();
    expect(requests, 2);
    await session.signOut();
    expect(await shipping.shipments.getShipments(), isEmpty);
    expect(await finance.budgets.getDepartmentBudgets(), isEmpty);
    expect(requests, 2);
  });

  test(
    'caller headers cannot replace the authenticated bearer identity',
    () async {
      final api = transport((request) async {
        expect(
          request.headers['Authorization'],
          'Bearer synthetic-account-token',
        );
        expect(request.headers['X-Request-Id'], 'fixture');
        return http.Response('{}', 200);
      });
      await api.get(
        Uri.parse('https://api.example.invalid/api/system/v1/Database/status'),
        headers: {
          'Authorization': 'Bearer untrusted',
          'X-Request-Id': 'fixture',
        },
      );
    },
  );

  test('transport failures keep collection/null/false fallbacks', () async {
    final failing = transport(
      (_) async => throw http.ClientException('Synthetic connection failure'),
    );
    final shipping = ShippingApi(transport: failing);
    expect(await shipping.shipments.getShipments(), isEmpty);
    expect(
      await shipping.shipments.getShipmentTracking('fixture-tracking'),
      isNull,
    );
    expect(
      await shipping.shipments.verifyAndDeliver(
        'fixture-shipment',
        '123456',
        null,
      ),
      isFalse,
    );
    expect(
      await FinanceApi(transport: failing).treasury.getCashFlowProjections(),
      isNotNull,
    );
  });
}
