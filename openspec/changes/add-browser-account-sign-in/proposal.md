# Browser account sign-in and trusted workspace sessions

Continue the local delivery by closing the normal sign-in gap left after `separate-workspace-profiles`. Preserve OE-SEC-001 resource-server validation and OE-SEC-002 role ceilings. The existing operational owner is the Open Ecommerce delivery/mobile roadmap TaskNote.

Use a maintained OIDC client for browser authorization-code sign-in with PKCE and issuer discovery. Password entry stays at the identity provider. Normal sessions derive identity and workspace from server-validated account claims; a local role chooser must never replace the account's token or grant extra workspaces. Administrator remains administrative only. Unknown or ambiguous business roles fail closed, with explicit administrator precedence.

Provide a sign-in gateway, session initialization/refresh/expiry handling and sign-out with local cleanup. Keep the build-flagged local demonstration separate. Verify default builds with real local issuer accounts and preserve the demo preview. No production deployment, new identity lifecycle automation, phone test, payment/fiscal call, remote push or application-data reset.
