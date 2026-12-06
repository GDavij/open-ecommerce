import { describe, expect, it, beforeEach, afterEach } from 'bun:test';
import { CarrierSimulator } from '../src/simulator/carrier-simulator';
import { StockSimulator } from '../src/simulator/stock-simulator';
import { SagaSimulator } from '../src/simulator/saga-simulator';
import { DigitalTwinServer } from '../src/server';

describe('Digital Twin Carrier Telemetry Simulator', () => {
  let carrier: CarrierSimulator;

  beforeEach(() => {
    carrier = new CarrierSimulator();
  });

  it('should generate valid São Paulo 3D GPS telemetry packets', () => {
    const packet = carrier.tick();
    expect(packet).toBeDefined();
    expect(packet.packetId).toStartWith('PKT-');
    expect(packet.sequenceNumber).toBe(1);
    expect(packet.vehiclePlate).toBe('BRA-2E19');
    expect(packet.courierName).toBe('Carlos Lima');
    expect(packet.lat).toBeLessThan(-23.0);
    expect(packet.lng).toBeLessThan(-46.0);
    expect(packet.altitudeMeters).toBeGreaterThan(700);
    expect(packet.speedKmh).toBeGreaterThan(0);
    expect(packet.headingDegrees).toBeGreaterThanOrEqual(0);
    expect(packet.headingDegrees).toBeLessThanOrEqual(360);
    expect(packet.batteryPercentage).toBeGreaterThan(0);
  });

  it('should increment odometer and maintain sequence integrity over multiple ticks', () => {
    const p1 = carrier.tick(1.0);
    const p2 = carrier.tick(1.0);
    expect(p2.sequenceNumber).toBe(2);
    expect(p2.odometerKm).toBeGreaterThanOrEqual(p1.odometerKm);
    expect(carrier.getTotalPacketsEmitted()).toBe(2);
  });
});

describe('Digital Twin Stock & Inventory Simulator', () => {
  let stock: StockSimulator;

  beforeEach(() => {
    stock = new StockSimulator();
  });

  it('should initialize with standard Brazilian hardware enterprise catalog', () => {
    const summary = stock.getSummary();
    expect(summary.catalogItemsCount).toBe(5);
    expect(summary.currentInventoryUnits).toBeGreaterThan(0);
    expect(summary.currentInventoryValueBrl).toBeGreaterThan(0);
  });

  it('should generate restock procurement events on tick', () => {
    const event = stock.tick();
    expect(event).toBeDefined();
    expect(event?.orderCode).toStartWith('RO-TWIN-');
    expect(event?.status).toBe('APPROVED');
    expect(event?.itemsCount).toBeGreaterThan(0);
    expect(event?.totalCostBrl).toBeGreaterThan(0);

    const summary = stock.getSummary();
    expect(summary.totalGeneratedUnits).toBeGreaterThan(0);
  });

  it('should execute seed stock bursts cleanly', () => {
    const result = stock.seedStockBurst(2);
    expect(result.addedUnits).toBe(100); // 5 items * 20 units
    expect(result.totalCostBrl).toBeGreaterThan(0);
  });
});

describe('Digital Twin Order Saga Simulator', () => {
  let saga: SagaSimulator;

  beforeEach(() => {
    saga = new SagaSimulator();
  });

  it('should spawn and advance orders across 5 Wolverine saga stages', () => {
    let spawned = false;
    for (let i = 0; i < 20; i++) {
      const res = saga.tick();
      if (res) spawned = true;
    }
    expect(spawned).toBe(true);

    const summary = saga.getSummary();
    expect(summary.totalDispatchedOrders).toBeGreaterThan(0);
  });
});

describe('Digital Twin HTTP Control Server Integration', () => {
  let server: DigitalTwinServer | null = null;
  const testPort = 5050;

  beforeEach(async () => {
    try {
      const probe = await fetch(`http://localhost:${testPort}/health`);
      if (probe.ok) {
        return; // Live daemon already running
      }
    } catch (_) {}

    server = new DigitalTwinServer();
    await server.start();
  });

  afterEach(async () => {
    if (server) {
      await server.stop();
      server = null;
    }
  });

  it('should respond to /health probe', async () => {
    const res = await fetch('http://localhost:5050/health');
    expect(res.status).toBe(200);
    const json = (await res.json()) as any;
    expect(json.status).toBe('UP');
    expect(json.enabled).toBe(true);
  });

  it('should report comprehensive status at /api/status', async () => {
    const res = await fetch('http://localhost:5050/api/status');
    expect(res.status).toBe(200);
    const json = (await res.json()) as any;
    expect(json.service).toBe('OpenEcommerce Digital Twin Simulator');
    expect(json.telemetry).toBeDefined();
    expect(json.stockSummary).toBeDefined();
    expect(json.orderSagaSummary).toBeDefined();
  });

  it('should toggle master switch when requested at /api/toggle', async () => {
    const resDisable = await fetch('http://localhost:5050/api/toggle', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ enabled: false })
    });
    expect(resDisable.status).toBe(200);
    const jsonDisable = (await resDisable.json()) as any;
    expect(jsonDisable.enabled).toBe(false);

    // Verify status reflects disabled
    const resStatus = await fetch('http://localhost:5050/api/status');
    const jsonStatus = (await resStatus.json()) as any;
    expect(jsonStatus.enabled).toBe(false);
    expect(jsonStatus.masterSwitch).toBe('STANDBY_DISABLED');

    // Toggle back on
    const resEnable = await fetch('http://localhost:5050/api/toggle', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ enabled: true })
    });
    expect(resEnable.status).toBe(200);
    const jsonEnable = (await resEnable.json()) as any;
    expect(jsonEnable.enabled).toBe(true);
  });

  it('should accept seed-stock request at /api/seed-stock', async () => {
    const res = await fetch('http://localhost:5050/api/seed-stock', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ multiplier: 1.5 })
    });
    expect(res.status).toBe(200);
    const json = (await res.json()) as any;
    expect(json.success).toBe(true);
    expect(json.seeded.addedUnits).toBeGreaterThan(0);
  });
});
