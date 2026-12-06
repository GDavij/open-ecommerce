# Personal-browser delivery acceptance and honest roster fields

Browser MCP 2.5 connected to Gabriel's Chrome on 2026-11-22. The restored API and restarted Keycloak support authenticated HR access. The new courier is visible and clock-out updates its state and duty count. Its card incorrectly shows a missing licence as Valid and renders empty vehicle/schedule punctuation.

## Change

Preserve absent vehicle, schedule and licence fields when decoding DriverShiftModel. Render missing licence data neutrally as CNH not provided, explicit licence validity distinctly, and missing vehicle/schedule as Not assigned/Not scheduled. Add regression coverage, rebuild Flutter web and verify through Browser MCP. Prepare clearly labelled synthetic delivery data and inspect tracking and incorrect/correct PIN interactions visually without resetting data.

## Boundaries

No new assignment UI, licence-verification service, real-phone GPS, production deployment, remote push or account-security change. Existing backend contracts and module boundaries stay in force. Owner: the existing Open Ecommerce delivery roadmap TaskNote.

## Additional reproduced boundary defects

A synthetic dispatch with a valid ISO timestamp carrying an explicit offset returned HTTP 500 because PostgreSQL rejects Local DateTime values for timestamptz. Shipment creation and dispatch now normalise ETAs to UTC; offset-free values follow the UTC convention. Regression tests cover all DateTime kinds and an actual offset-bearing API request/fresh read. The roster header also wraps when its text and sector badge do not fit on one line.

Browser inspection also confirmed that ETA rendering displayed UTC clock time instead of the browser's local time and substituted the current time for a missing ETA. The logistics list/fullscreen detail now format existing ETAs locally and show Not scheduled when absent; shipment creation dates are formatted locally too.
