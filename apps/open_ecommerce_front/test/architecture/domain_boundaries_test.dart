import 'dart:io';

import 'package:flutter_test/flutter_test.dart';

void main() {
  final imports = RegExp(r'''(?:import|export)\s+['"]([^'"]+)['"]''');

  String? localPath(File file, String uri) {
    const package = 'package:open_ecommerce_front/';
    if (uri.startsWith(package)) return uri.substring(package.length);
    if (Uri.parse(uri).hasScheme) return null;
    final resolved = file.absolute.uri.resolve(uri).toString();
    final root = Directory('lib').absolute.uri.toString();
    return resolved.startsWith(root) ? resolved.substring(root.length) : null;
  }

  test('shared networking and authentication do not depend on business modules or UI', () {
    for (final directory in ['lib/core/network', 'lib/core/auth']) {
      for (final file in Directory(
        directory,
      ).listSync(recursive: true).whereType<File>()) {
        if (!file.path.endsWith('.dart')) continue;
        for (final match in imports.allMatches(file.readAsStringSync())) {
          final path = localPath(file, match.group(1)!);
          if (path == null) continue;
          expect(path, isNot(startsWith('domains/')), reason: file.path);
          expect(path, isNot(startsWith('features/')), reason: file.path);
          expect(path, isNot(startsWith('shared/')), reason: file.path);
        }
      }
    }
  });

  test('domain modules do not import workspace presentation or another domain implementation', () {
    final root = Directory('lib/domains');
    for (final module in root.listSync().whereType<Directory>()) {
      final domain = module.uri.pathSegments.where((s) => s.isNotEmpty).last;
      for (final file in module.listSync(recursive: true).whereType<File>()) {
        if (!file.path.endsWith('.dart')) continue;
        for (final match in imports.allMatches(file.readAsStringSync())) {
          final uri = match.group(1)!;
          final path = localPath(file, uri);
          if (path == null) continue;
          expect(path, isNot(startsWith('features/')), reason: file.path);
          expect(path, isNot(startsWith('shared/')), reason: file.path);
          final importedDomain = RegExp(r'^domains/([^/]+)/')
              .firstMatch(path)
              ?.group(1);
          if (importedDomain != null) {
            expect(importedDomain, domain, reason: '${file.path} imports $uri');
          }
        }
      }
    }
  });
}
