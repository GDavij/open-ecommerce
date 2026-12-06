import 'package:flutter/material.dart';

/// Bespoke Color Palette for Open Ecommerce supporting Dark and Light/White themes.
/// Includes a dynamic isDark toggle with zero-restart real-time switching.
class AppColors {
  static bool isDarkState = false;

  static bool get isDark => isDarkState;
  static set isDark(bool value) {
    isDarkState = value;
  }

  // Void & Surfaces
  static Color get background => isDark ? const Color(0xFF070A0F) : const Color(0xFFF8FAFC);
  static Color get voidBackground => background;
  static Color get surface => isDark ? const Color(0xFF0C1018) : const Color(0xFFFFFFFF);
  static Color get surfaceElevated => isDark ? const Color(0xFF131924) : const Color(0xFFF1F5F9);
  static Color get surfaceOverlay => isDark ? const Color(0xFF1A2232) : const Color(0xFFE2E8F0);

  // Borders & Dividers
  static Color get border => isDark ? const Color(0xFF192030) : const Color(0xFFE2E8F0);
  static Color get borderSubtle => isDark ? const Color(0x1AFFFFFF) : const Color(0x0F000000);
  static Color get borderHover => isDark ? const Color(0xFF29354D) : const Color(0xFFCBD5E1);

  // Accents & Brand
  static const Color primary = Color(0xFF6366F1); // Electric Indigo
  static const Color primaryHover = Color(0xFF818CF8);
  static const Color primaryGlow = Color(0x336366F1);

  // Functional Status
  static const Color success = Color(0xFF10B981); // Emerald Green
  static const Color successBg = Color(0x1A10B981);
  static const Color successGlow = successBg;
  static const Color successBorder = Color(0x3310B981);

  static const Color warning = Color(0xFFF59E0B); // Amber
  static const Color warningBg = Color(0x1AF59E0B);
  static const Color warningBorder = Color(0x33F59E0B);

  static const Color error = Color(0xFFEF4444); // Crimson Rose
  static const Color errorBg = Color(0x1AEF4444);

  static const Color info = Color(0xFF38BDF8); // Sky Blue
  static const Color infoBg = Color(0x1A38BDF8);

  // Text Hierarchy
  static Color get textPrimary => isDark ? const Color(0xFFF8FAFC) : const Color(0xFF0F172A);
  static Color get textSecondary => isDark ? const Color(0xFF94A3B8) : const Color(0xFF475569);
  static Color get textMuted => isDark ? const Color(0xFF64748B) : const Color(0xFF94A3B8);
  static Color get textDisabled => isDark ? const Color(0xFF475569) : const Color(0xFFCBD5E1);
}
