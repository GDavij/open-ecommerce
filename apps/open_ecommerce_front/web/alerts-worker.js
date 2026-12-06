self.addEventListener('install', () => {
  self.skipWaiting();
});

self.addEventListener('activate', (event) => {
  event.waitUntil(self.clients.claim());
});

self.addEventListener('push', (event) => {
  let payload = { trackingNumber: '', status: 'Update' };
  try {
    payload = event.data ? event.data.json() : payload;
  } catch (_) {}
  const title = 'Open Ecommerce';
  const body = payload.trackingNumber
    ? `${payload.trackingNumber} is ${payload.status}`
    : 'Shipment status changed';
  event.waitUntil(self.registration.showNotification(title, { body }));
});

self.addEventListener('notificationclick', (event) => {
  event.notification.close();
});
