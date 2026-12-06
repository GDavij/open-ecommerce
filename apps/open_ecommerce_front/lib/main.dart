import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'core/theme/app_theme.dart';
import 'shared/layouts/account_gate.dart';

void main() {
  WidgetsFlutterBinding.ensureInitialized();
  runApp(const OpenEcommerceApp());
}

class OpenEcommerceApp extends StatelessWidget {
  const OpenEcommerceApp({super.key});

  @override
  Widget build(BuildContext context) {
    return ValueListenableBuilder<ThemeMode>(
      valueListenable: ThemeController.mode,
      builder: (context, themeMode, _) {
        final isDark = themeMode == ThemeMode.dark;
        final overlayStyle = isDark
            ? const SystemUiOverlayStyle(
                statusBarColor: Colors.transparent,
                statusBarIconBrightness: Brightness.light,
                systemNavigationBarColor: Color(0xFF070A0F),
                systemNavigationBarIconBrightness: Brightness.light,
                systemNavigationBarDividerColor: Color(0xFF192030),
              )
            : const SystemUiOverlayStyle(
                statusBarColor: Colors.transparent,
                statusBarIconBrightness: Brightness.dark,
                systemNavigationBarColor: Color(0xFFFFFFFF),
                systemNavigationBarIconBrightness: Brightness.dark,
                systemNavigationBarDividerColor: Color(0xFFE2E8F0),
              );
        return MaterialApp(
          title: 'Open Ecommerce - Modular Logistics & ERP',
          debugShowCheckedModeBanner: false,
          themeMode: themeMode,
          theme: AppTheme.lightTheme,
          darkTheme: AppTheme.darkTheme,
          home: AnnotatedRegion<SystemUiOverlayStyle>(
            value: overlayStyle,
            child: AccountGate(key: ValueKey(themeMode)),
          ),
        );
      },
    );
  }
}
