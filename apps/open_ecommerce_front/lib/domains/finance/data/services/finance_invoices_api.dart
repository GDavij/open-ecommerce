import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';
import 'package:open_ecommerce_front/core/models/finance_model.dart';

class FinanceInvoicesApi extends ApiService {
  FinanceInvoicesApi({super.transport});

  Future<List<VendorInvoiceModel>> getVendorInvoices() async {
    try {
      final response = await transport.get(
        Uri.parse('$baseUrl/api/finance/v1/FinanceInvoices'),
      );
      if (response.statusCode == 200) {
        final List<dynamic> list = jsonDecode(response.body);
        return list
            .map((e) => VendorInvoiceModel.fromJson(e as Map<String, dynamic>))
            .toList();
      }
    } catch (_) {}
    return [];
  }

  Future<bool> settleVendorInvoice(String invoiceId) async {
    try {
      final response = await transport.post(
        Uri.parse('$baseUrl/api/finance/v1/FinanceInvoices/$invoiceId/pay'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'invoiceId': invoiceId,
          'paymentReference': 'ledger-$invoiceId',
        }),
      );
      return response.statusCode == 200;
    } catch (_) {
      return false;
    }
  }
}
