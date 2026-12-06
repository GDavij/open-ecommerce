class AuthConfiguration {
  static const apiBaseUrl = String.fromEnvironment(
    'OPEN_ECOMMERCE_API_URL',
    defaultValue: 'http://localhost:5000',
  );
  static const authority = String.fromEnvironment(
    'OPEN_ECOMMERCE_OIDC_AUTHORITY',
    defaultValue: 'http://localhost:8085/realms/openecommerce',
  );
  static const clientId = String.fromEnvironment(
    'OPEN_ECOMMERCE_OIDC_CLIENT_ID',
    defaultValue: 'open-ecommerce-browser',
  );
  static const demoEnabled = bool.fromEnvironment(
    'OPEN_ECOMMERCE_DEMO_PROFILES',
  );
}
