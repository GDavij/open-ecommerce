import { expect, test } from '@playwright/test';

test('local feature flags force the payment, logistics, and approval doubles', async ({ request }) => {
  const doubles = [
    ['http://127.0.0.1:5071/healthz', 'http://127.0.0.1:5071/v1/authorize', 'payment', 'decline', false],
    ['http://127.0.0.1:5072/healthz', 'http://127.0.0.1:5072/v1/dispatch', 'logistics', 'dispatch', true],
    ['http://127.0.0.1:5073/healthz', 'http://127.0.0.1:5073/v1/decide', 'approval', 'approve', true],
  ] as const;

  for (const [healthUrl, url, service, scenario, approved] of doubles) {
    const health = await request.get(healthUrl);
    expect(health.ok(), await health.text()).toBeTruthy();
    const healthBody = await health.json();
    expect(healthBody.service).toBe(service);
    expect(healthBody.callsNetwork).toBe(false);

    const response = await request.post(url, {
      data: { subject: 'playwright', featureFlag: scenario },
      headers: { 'X-Open-Ecommerce-Scenario-Flag': scenario },
    });
    expect(response.ok(), await response.text()).toBeTruthy();
    const body = await response.json();
    expect(body.service).toBe(service);
    expect(body.forced).toBe(true);
    expect(body.source).toBe('feature-flag');
    expect(body.scenario).toBe(scenario);
    expect(body.approved).toBe(approved);
    expect(body.callsNetwork).toBe(false);
    if (service === 'logistics') expect(String(body.trackingNumber)).toMatch(/^QA-LOG-/);
  }
});
