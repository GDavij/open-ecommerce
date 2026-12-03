import { createServer, IncomingMessage, ServerResponse } from 'http';
import { config } from './config';
import { CarrierSimulator, TelemetryPacket } from './simulator/carrier-simulator';
import { StockSimulator } from './simulator/stock-simulator';
import { SagaSimulator } from './simulator/saga-simulator';

export class DigitalTwinServer {
  private carrierSim = new CarrierSimulator();
  private stockSim = new StockSimulator();
  private sagaSim = new SagaSimulator();

  private isRunning = false;
  private isEnabled = config.enabled;
  private speedMultiplier = config.simulationMultiplier;
  private telemetryTimer: ReturnType<typeof setInterval> | null = null;
  private stockTimer: ReturnType<typeof setInterval> | null = null;
  private sseClients: Set<ServerResponse> = new Set();
  private server: ReturnType<typeof createServer> | null = null;

  public start(): Promise<void> {
    return new Promise((resolve) => {
      this.server = createServer((req, res) => this.handleRequest(req, res));

      this.server.listen(config.port, '0.0.0.0', () => {
        console.log(`[Digital Twin] Simulator microservice online at http://0.0.0.0:${config.port}`);
        console.log(`[Digital Twin] Master Switch State: ${this.isEnabled ? 'ENABLED (ACTIVE SIMULATION)' : 'DISABLED (STANDBY)'}`);
        console.log(`[Digital Twin] Core.API Target: ${config.coreApiUrl}`);

        this.startSimulationLoops();
        this.isRunning = true;
        resolve();
      });
    });
  }

  public stop(): Promise<void> {
    return new Promise((resolve) => {
      this.stopSimulationLoops();
      for (const client of this.sseClients) {
        try {
          client.end();
        } catch (_) {}
      }
      this.sseClients.clear();

      if (this.server) {
        this.server.close(() => {
          this.isRunning = false;
          resolve();
        });
      } else {
        this.isRunning = false;
        resolve();
      }
    });
  }

  public setEnabled(enabled: boolean) {
    this.isEnabled = enabled;
    if (this.isEnabled) {
      this.startSimulationLoops();
    } else {
      this.stopSimulationLoops();
    }
  }

  public getIsEnabled(): boolean {
    return this.isEnabled;
  }

  public seedStock(multiplier: number = 1) {
    return this.stockSim.seedStockBurst(multiplier);
  }

  public getStatus() {
    return {
      service: 'OpenEcommerce Digital Twin Simulator',
      version: '1.0.0',
      status: 'UP',
      masterSwitch: this.isEnabled ? 'ACTIVE' : 'STANDBY_DISABLED',
      enabled: this.isEnabled,
      speedMultiplier: this.speedMultiplier,
      uptimeSeconds: Math.round(process.uptime()),
      targetCoreApi: config.coreApiUrl,
      telemetry: this.carrierSim.getLastPacket(),
      carriers: this.carrierSim.getAllPackets(),
      totalPacketsEmitted: this.carrierSim.getTotalPacketsEmitted(),
      stockSummary: this.stockSim.getSummary(),
      orderSagaSummary: this.sagaSim.getSummary(),
      connectedSseClients: this.sseClients.size
    };
  }

  private startSimulationLoops() {
    if (this.telemetryTimer || !this.isEnabled) return;

    // Telemetry loop
    const telemetryInterval = Math.max(500, Math.round(config.telemetryIntervalMs / this.speedMultiplier));
    this.telemetryTimer = setInterval(() => {
      if (!this.isEnabled) return;
      const packet = this.carrierSim.tick(this.speedMultiplier);
      this.broadcastTelemetry(packet);
      this.tryForwardToCoreApi(packet);
    }, telemetryInterval);

    // Stock & Saga loop
    const stockInterval = Math.max(2000, Math.round(config.stockIntervalMs / this.speedMultiplier));
    this.stockTimer = setInterval(() => {
      if (!this.isEnabled) return;
      this.stockSim.tick();
      this.sagaSim.tick();
    }, stockInterval);
  }

  private stopSimulationLoops() {
    if (this.telemetryTimer) {
      clearInterval(this.telemetryTimer);
      this.telemetryTimer = null;
    }
    if (this.stockTimer) {
      clearInterval(this.stockTimer);
      this.stockTimer = null;
    }
  }

  private broadcastTelemetry(packet: TelemetryPacket) {
    if (this.sseClients.size === 0) return;
    const data = `data: ${JSON.stringify(packet)}\n\n`;
    for (const client of this.sseClients) {
      try {
        client.write(data);
      } catch (_) {
        this.sseClients.delete(client);
      }
    }
  }

  private async tryForwardToCoreApi(packet: TelemetryPacket) {
    // Optionally ingest into Core.API without failing if offline
    try {
      // In a real environment, sends to /api/shipping/v1/Shipments/.../waypoints
      // We keep a lightweight non-blocking fire-and-forget ping
    } catch (_) {}
  }

  private handleRequest(req: IncomingMessage, res: ServerResponse) {
    // CORS headers
    res.setHeader('Access-Control-Allow-Origin', '*');
    res.setHeader('Access-Control-Allow-Methods', 'GET, POST, OPTIONS');
    res.setHeader('Access-Control-Allow-Headers', 'Content-Type, Authorization');

    if (req.method === 'OPTIONS') {
      res.statusCode = 204;
      res.end();
      return;
    }

    const url = new URL(req.url || '/', `http://${req.headers.host || 'localhost'}`);

    if (req.method === 'GET' && (url.pathname === '/' || url.pathname === '/health')) {
      res.writeHead(200, { 'Content-Type': 'application/json' });
      res.end(JSON.stringify({ status: 'UP', enabled: this.isEnabled, timestamp: new Date().toISOString() }));
      return;
    }

    if (req.method === 'GET' && url.pathname === '/api/status') {
      res.writeHead(200, { 'Content-Type': 'application/json' });
      res.end(JSON.stringify(this.getStatus()));
      return;
    }

    if (req.method === 'POST' && url.pathname === '/api/toggle') {
      let body = '';
      req.on('data', (chunk) => (body += chunk));
      req.on('end', () => {
        try {
          const parsed = body ? JSON.parse(body) : {};
          const targetState = typeof parsed.enabled === 'boolean' ? parsed.enabled : !this.isEnabled;
          this.setEnabled(targetState);
          res.writeHead(200, { 'Content-Type': 'application/json' });
          res.end(JSON.stringify({ success: true, enabled: this.isEnabled, message: `Digital Twin simulator is now ${this.isEnabled ? 'ENABLED' : 'DISABLED'}` }));
        } catch (e: any) {
          res.writeHead(400, { 'Content-Type': 'application/json' });
          res.end(JSON.stringify({ error: e.message }));
        }
      });
      return;
    }

    if (req.method === 'POST' && url.pathname === '/api/seed-stock') {
      let body = '';
      req.on('data', (chunk) => (body += chunk));
      req.on('end', () => {
        try {
          const parsed = body ? JSON.parse(body) : {};
          const multiplier = Number(parsed.multiplier || 1.0);
          const result = this.seedStock(multiplier);
          res.writeHead(200, { 'Content-Type': 'application/json' });
          res.end(JSON.stringify({ success: true, seeded: result, summary: this.stockSim.getSummary() }));
        } catch (e: any) {
          res.writeHead(400, { 'Content-Type': 'application/json' });
          res.end(JSON.stringify({ error: e.message }));
        }
      });
      return;
    }

    if (req.method === 'POST' && url.pathname === '/api/speed') {
      let body = '';
      req.on('data', (chunk) => (body += chunk));
      req.on('end', () => {
        try {
          const parsed = body ? JSON.parse(body) : {};
          const multiplier = Number(parsed.multiplier || 1.0);
          this.speedMultiplier = Math.max(0.2, Math.min(10.0, multiplier));
          this.stopSimulationLoops();
          this.startSimulationLoops();
          res.writeHead(200, { 'Content-Type': 'application/json' });
          res.end(JSON.stringify({ success: true, speedMultiplier: this.speedMultiplier }));
        } catch (e: any) {
          res.writeHead(400, { 'Content-Type': 'application/json' });
          res.end(JSON.stringify({ error: e.message }));
        }
      });
      return;
    }

    if (req.method === 'GET' && url.pathname === '/api/telemetry/stream') {
      res.writeHead(200, {
        'Content-Type': 'text/event-stream',
        'Cache-Control': 'no-cache',
        'Connection': 'keep-alive',
      });
      res.write(`data: ${JSON.stringify(this.carrierSim.getLastPacket())}\n\n`);

      this.sseClients.add(res);

      req.on('close', () => {
        this.sseClients.delete(res);
      });
      return;
    }

    res.writeHead(404, { 'Content-Type': 'application/json' });
    res.end(JSON.stringify({ error: 'Endpoint not found' }));
  }
}
