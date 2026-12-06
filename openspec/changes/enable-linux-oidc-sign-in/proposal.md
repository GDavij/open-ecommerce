# Native Linux sign-in and tracking parity

The Linux desktop uses the existing account and workspace flow. Its default browser returns the OIDC response over HTTP to `http://127.0.0.1:17683/oidc/callback`. The public client registers this exact address for sign-in and logout and retains Authorization Code with S256 PKCE. The Web and Android redirect addresses stay in the same client. Account access still requires strict issuer validation and the API-verified workspace.

The desktop listener binds IPv4 loopback before opening the browser. It checks the current request state before consuming the callback, so an older browser tab cannot consume a later attempt. The application owns this listener to support cancellation. The OIDC library continues to generate state and PKCE parameters, exchange the code and validate tokens. Cancellation, a browser launch failure, an occupied port or a two-minute deadline leaves the app able to retry. Returning focus alone leaves the attempt pending. Local logout clears workspace access immediately and holds re-entry until provider logout and local credential cleanup finish.

The courier cockpit on Web and Linux labels the existing server-fed tracking view and disables the device GPS control when no local position source is configured.
