import 'package:flutter/material.dart';

/// Standardized layout, sizing, and motion tokens for the Open Ecommerce Design System.
class AppLayout {
  static const double pagePaddingDesktop = 28.0;
  static const double pagePaddingMobile = 16.0;
  static const double cardPadding = 20.0;
  static const double sectionGap = 20.0;
  static const double itemGap = 12.0;

  static const double controlHeight = 40.0;
  static const double compactControlHeight = 36.0;
  static const double radiusCard = 12.0;
  static const double radiusControl = 8.0;
  static const double radiusPill = 20.0;

  static const Duration motionFast = Duration(milliseconds: 160);
  static const Duration motionStandard = Duration(milliseconds: 220);
  static const Curve motionCurve = Curves.easeOutCubic;

  static double pagePadding(BuildContext context) {
    return MediaQuery.sizeOf(context).width >= 1000
        ? pagePaddingDesktop
        : pagePaddingMobile;
  }

  static Duration effectiveDuration(BuildContext context, Duration base) {
    return MediaQuery.disableAnimationsOf(context) ? Duration.zero : base;
  }
}
