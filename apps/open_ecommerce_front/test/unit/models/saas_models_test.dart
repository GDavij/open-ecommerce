import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/models/saas_models.dart';

void main() {
  group('SaaS & Multi-Tenant Models Unit Tests', () {
    test('TenantModel parses JSON correctly with plan tier and getters', () {
      final json = {
        'id': 'tenant-apple-01',
        'name': 'Apple Store Brasil Enterprise',
        'slug': 'apple-brasil',
        'planTier': 2,
        'status': 0,
        'customDomain': 'store.apple.com.br',
        'maxMonthlyShipments': 50000,
        'maxLogisticsHubs': 10,
        'enable3dDigitalTwin': true,
        'enableCustomWebhooks': true,
        'createdAt': '2026-05-01T10:00:00Z',
        'contactEmail': 'enterprise@apple.com.br',
      };

      final tenant = TenantModel.fromJson(json);
      expect(tenant.id, 'tenant-apple-01');
      expect(tenant.name, 'Apple Store Brasil Enterprise');
      expect(tenant.slug, 'apple-brasil');
      expect(tenant.planTier, 2);
      expect(tenant.tierName, 'Enterprise');
      expect(tenant.planTierName, 'Enterprise');
      expect(tenant.enable3dDigitalTwin, isTrue);
      expect(tenant.enableCustomWebhooks, isTrue);
      expect(tenant.customDomain, 'store.apple.com.br');
    });

    test('SaasPlanModel parses JSON correctly', () {
      final json = {
        'tier': 1,
        'name': 'Professional',
        'monthlyPriceBrl': 499.00,
        'maxShipments': 2500,
        'maxHubs': 5,
        'enable3dMap': true,
        'enableWebhooks': true,
        'dedicatedSla': false,
        'highlightFeatures': ['Multi-carrier quotes', 'Signed Webhooks Outbox'],
      };

      final plan = SaasPlanModel.fromJson(json);
      expect(plan.name, 'Professional');
      expect(plan.monthlyPriceBrl, 499.00);
      expect(plan.maxShipments, 2500);
      expect(plan.maxHubs, 5);
      expect(plan.enable3dMap, isTrue);
      expect(plan.enableWebhooks, isTrue);
      expect(plan.highlightFeatures.length, 2);
      expect(plan.highlightFeatures.first, 'Multi-carrier quotes');
    });

    test('SaasSubscriptionModel parses JSON correctly with nested tenant and plan', () {
      final sub = SaasSubscriptionModel.fromJson({
        'tenant': {
          'id': 'tenant-zebra-02',
          'name': 'Zebra Logistics LatAm Pro',
          'slug': 'zebra-latam',
          'planTier': 1,
          'status': 0,
          'maxMonthlyShipments': 2500,
          'maxLogisticsHubs': 5,
          'enable3dDigitalTwin': true,
          'enableCustomWebhooks': true,
          'contactEmail': 'ops@zebra.com',
        },
        'plan': {
          'tier': 1,
          'name': 'Professional',
          'monthlyPriceBrl': 499.00,
          'maxShipments': 2500,
          'maxHubs': 5,
          'enable3dMap': true,
          'enableWebhooks': true,
          'dedicatedSla': false,
          'highlightFeatures': ['Multi-carrier quotes'],
        },
        'currentMonthShipments': 1250,
        'currentMonthInvoices': 800,
        'activeHubsCount': 3,
        'totalApiRequests': 15000,
        'monthlyRecurringRevenueBrl': 499.00,
        'nextBillingDate': '2026-11-30T23:59:59Z',
      });

      expect(sub.tenant.id, 'tenant-zebra-02');
      expect(sub.plan.name, 'Professional');
      expect(sub.currentMonthShipments, 1250);
      expect(sub.currentMonthInvoices, 800);
      expect(sub.activeHubsCount, 3);
      expect(sub.monthlyRecurringRevenueBrl, 499.00);
    });

    test('ApiKeyModel parses JSON and exposes key properties', () {
      final key = ApiKeyModel.fromJson({
        'id': 'key-101',
        'tenantId': 'tenant-apple-01',
        'name': 'Staging Backend API',
        'keyMasked': 'example',
        'keyHash': '0000000000000000000000000000000000000000000000000000000000000000',
        'scopes': ['orders:create', 'logistics:read', 'webhooks:listen'],
        'createdAt': '2026-11-01T12:00:00Z',
        'lastUsedAt': '2026-11-07T15:30:00Z',
        'isActive': true,
      });

      expect(key.id, 'key-101');
      expect(key.name, 'Staging Backend API');
      expect(key.keyMasked, 'example');
      expect(key.scopes.contains('orders:create'), isTrue);
      expect(key.isActive, isTrue);
    });

    test('WebhookEndpointModel and DeliveryLog parse accurately', () {
      final endpoint = WebhookEndpointModel.fromJson({
        'id': 'wh-202',
        'tenantId': 'tenant-apple-01',
        'url': 'https://api.apple.com.br/webhooks/oe',
        'secret': 'example',
        'subscribedEvents': ['OrderPlaced', 'ShipmentDelivered'],
        'isActive': true,
        'createdAt': '2026-11-07T14:00:00Z',
      });

      expect(endpoint.id, 'wh-202');
      expect(endpoint.url, 'https://api.apple.com.br/webhooks/oe');
      expect(endpoint.subscribedEvents.length, 2);

      final log = WebhookDeliveryLogModel.fromJson({
        'id': 'log-303',
        'webhookEndpointId': 'wh-202',
        'event': 'OrderPlaced',
        'statusCode': 200,
        'payloadJson': '{"orderNumber":"OE-ORD-001"}',
        'signatureSha256': 'a1b2c3d4e5f6g7h8i9j0k1l2m3n4o5p6',
        'durationMs': 42,
        'timestamp': '2026-11-07T14:00:05Z',
      });

      expect(log.id, 'log-303');
      expect(log.statusCode, 200);
      expect(log.durationMs, 42);
      expect(log.signatureSha256, 'a1b2c3d4e5f6g7h8i9j0k1l2m3n4o5p6');
    });

    test('CarrierRateQuoteModel and StorefrontCheckoutResponseModel parse accurately', () {
      final quote = CarrierRateQuoteModel.fromJson({
        'carrierName': 'Loggi Express',
        'carrierKey': 'LOGGI_EXP',
        'serviceType': 'Same-Day Express',
        'shippingPriceBrl': 24.50,
        'estimatedDeliveryDays': 1,
        'estimatedDeliveryDate': 'Tomorrow',
        'isRecommended': true,
      });

      expect(quote.carrierName, 'Loggi Express');
      expect(quote.shippingPriceBrl, 24.50);
      expect(quote.estimatedDeliveryDays, 1);
      expect(quote.isRecommended, isTrue);

      final checkout = StorefrontCheckoutResponseModel.fromJson({
        'orderId': 'ord-test-999',
        'orderNumber': 'OE-ORD-99999',
        'trackingNumber': 'BR-SP-2026-9999',
        'nfeAccessKey': '35261101077947000192550010000000000000001234',
        'subtotalBrl': 1500.00,
        'shippingBrl': 24.50,
        'totalBrl': 1524.50,
        'status': 'PLACED',
        'pixQrCode': '00020126580014br.gov.bcb.pix0136oe-pix@test.com',
        'estimatedDeliveryDate': 'Tomorrow',
        'createdAt': '2026-11-07T15:00:00Z',
      });

      expect(checkout.orderId, 'ord-test-999');
      expect(checkout.orderNumber, 'OE-ORD-99999');
      expect(checkout.trackingNumber, 'BR-SP-2026-9999');
      expect(checkout.nfeAccessKey.length, 44);
      expect(checkout.totalBrl, 1524.50);
    });
  });
}
