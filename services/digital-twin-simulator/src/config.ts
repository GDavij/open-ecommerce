export interface SimulatorConfig {
  port: number;
  coreApiUrl: string;
  telemetryIntervalMs: number;
  stockIntervalMs: number;
  enabled: boolean;
  simulationMultiplier: number;
}

export const config: SimulatorConfig = {
  port: Number(process.env.SIMULATOR_PORT || 5050),
  coreApiUrl: process.env.CORE_API_URL || 'http://localhost:5000',
  telemetryIntervalMs: Number(process.env.TELEMETRY_INTERVAL_MS || 1200),
  stockIntervalMs: Number(process.env.STOCK_INTERVAL_MS || 6000),
  enabled: process.env.SIMULATOR_ENABLED !== 'false',
  simulationMultiplier: 1.0,
};
