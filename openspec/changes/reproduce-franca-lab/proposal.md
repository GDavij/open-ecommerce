# Reproduce the Franca tracking demonstration

## Why

The delivery roadmap calls for a repeatable synthetic Franca route through the existing Shipping ingestion, persistence and client observation path. The diagnostic demo is distinct from the physical-phone and clean-data acceptance plan.

## What changes

- Replay a timed synthetic route against a labelled shipment in a dedicated local environment.
- Compare the sent coordinates with the shipment's persisted tracking history and inspect live updates in Flutter Web and Linux.
- Record setup, role boundaries, confirmation of delivery and repeated-run procedure without requiring a physical phone.

This change exercises the existing shipping and tracking requirements. Its technical choices belong here and in the operator documentation.
