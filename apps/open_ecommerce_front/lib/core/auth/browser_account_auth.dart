import 'account_auth.dart';
import 'browser_account_auth_stub.dart'
    if (dart.library.js_interop) 'browser_account_auth_web.dart'
    if (dart.library.io) 'mobile_account_auth.dart'
    as platform;

AccountAuth createBrowserAccountAuth() => platform.createBrowserAccountAuth();
