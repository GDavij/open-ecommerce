# Verify two-product checkout through the API

## Why

The Ordering unit test exercises payment refusal with two reservations while simulating persistence and messaging. The existing commerce integration exercises a single product. This change verifies the existing checkout contract with two distinct products through the hosted API and the module infrastructure.

## What changes

- Exercise the catalogue, cart, payment refusal and successful retry in a dedicated acceptance instance with synthetic fixtures.
- Register the existing scoped brand and product creation handlers with Wolverine. The live fixture exposed a missing route that blocked catalogue entry creation at the API.
- Map cart item IDs as domain-generated so the persistence layer inserts a new line added to an existing cart.
- Verify stock total, reserved and available quantities, the cart, the order lookup and order event activity. Use the paid checkout as a positive control for event observation.
- Record reproducible isolation, execution and results. The existing checkout behavior and requirement identifiers govern this verification.

## Authority

[Order checkout](../add-order-checkout-engine/specs/order-checkout/spec.md), OE-ARCH-002, OE-DATA-001 and OE-TEST-001. The delivery task is Open Ecommerce - Flagship Modular Monolith delivery and mobile tracking roadmap.
