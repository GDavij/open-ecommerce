import 'package:flutter/material.dart';

import 'package:open_ecommerce_front/domains/dashboard/data/dashboard_api.dart';
import '../../../shared/components/metric_card.dart';

class DashboardScreen extends StatefulWidget {
  final Function(int) onNavigate;
  final Function(String)? onNavigateToModule;
  const DashboardScreen({
    super.key,
    required this.onNavigate,
    this.onNavigateToModule,
  });
  @override
  State<DashboardScreen> createState() => _DashboardScreenState();
}

class _DashboardScreenState extends State<DashboardScreen> {
  late Future<Map<String, dynamic>?> _overview;
  @override
  void initState() {
    super.initState();
    _overview = DashboardApi().overview.getExecutiveOverview();
  }

  @override
  Widget build(BuildContext context) => FutureBuilder<Map<String, dynamic>?>(
    future: _overview,
    builder: (context, snapshot) {
      if (snapshot.connectionState != ConnectionState.done) {
        return const Center(child: CircularProgressIndicator());
      }
      final data = snapshot.data;
      return ListView(
        padding: const EdgeInsets.all(24),
        children: [
          Wrap(
            spacing: 16,
            runSpacing: 12,
            alignment: WrapAlignment.spaceBetween,
            children: [
              Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(
                    'Executive Dashboard',
                    style: Theme.of(context).textTheme.headlineMedium,
                  ),
                  const Text(
                    'Read-only enterprise overview. Operational changes belong to the responsible workspace.',
                  ),
                ],
              ),
              OutlinedButton.icon(
                onPressed: () => setState(
                  () => _overview = DashboardApi().overview.getExecutiveOverview(),
                ),
                icon: const Icon(Icons.refresh),
                label: const Text('Refresh Overview'),
              ),
            ],
          ),
          const SizedBox(height: 24),
          if (data == null)
            const Text('The overview is unavailable for this account.')
          else
            Wrap(
              spacing: 16,
              runSpacing: 16,
              children: [
                for (final entry in {
                  'shipments': 'SHIPMENTS',
                  'activeShipments': 'ACTIVE DELIVERIES',
                  'deliveredShipments': 'DELIVERED',
                  'invoices': 'FISCAL INVOICES',
                  'orders': 'CUSTOMER ORDERS',
                  'stockItems': 'CATALOGUE ITEMS',
                }.entries)
                  SizedBox(
                    width: 280,
                    child: MetricCard(
                      title: entry.value,
                      value: '${data[entry.key] ?? 0}',
                      subtitle: 'Current workspace',
                      icon: Icons.analytics_outlined,
                    ),
                  ),
              ],
            ),
        ],
      );
    },
  );
}
