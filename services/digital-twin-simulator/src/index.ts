import { DigitalTwinServer } from './server';

const server = new DigitalTwinServer();
server.start().catch((err) => {
  console.error('[Digital Twin] Fatal server startup error:', err);
  process.exit(1);
});

process.on('SIGINT', async () => {
  console.log('\n[Digital Twin] Gracefully shutting down simulator...');
  await server.stop();
  process.exit(0);
});

process.on('SIGTERM', async () => {
  console.log('\n[Digital Twin] SIGTERM received, stopping simulator...');
  await server.stop();
  process.exit(0);
});
