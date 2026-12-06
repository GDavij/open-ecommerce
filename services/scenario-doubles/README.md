# Scenario doubles

Three local microservices force payment, logistics, and approval behaviour for tests.

They do not call a payment provider, a carrier, or an approver. Each answer is chosen by:

1. A feature flag (`X-Open-Ecommerce-Flag-Payment`, `X-Open-Ecommerce-Flag-Logistics`, `X-Open-Ecommerce-Flag-Approval`, or `OPEN_ECOMMERCE_FLAG_*`). The flag wins.
2. Otherwise a row in the SQLite table `scenario_controls` (`service`, `enabled`, `scenario`).

Forcing is refused when the host environment is outside Development or Testing.

Scenarios: `approve`, `dispatch`, `decline`, `fail`, `hold`, `off`.

Default ports: payment `5071`, logistics `5072`, approval `5073`.
