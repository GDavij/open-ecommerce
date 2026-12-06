import { expect, test, type Page } from '@playwright/test';

async function enableSemantics(page: Page) {
  await page.goto('/');
  await page.waitForSelector('[aria-label="Enable accessibility"]');
  await page.evaluate(() => {
    document.querySelector<HTMLElement>('[aria-label="Enable accessibility"]')?.click();
  });
  await expect(page.getByText('Open Ecommerce').first()).toBeVisible();
}

test('dashboard and the main web flows render', async ({ page }) => {
  test.setTimeout(180_000);
  page.on('console', (message) => {
    console.log(`[browser:${message.type()}] ${message.text()}`);
  });
  page.on('pageerror', (error) => {
    console.log(`[pageerror] ${error.message}`);
  });
  await enableSemantics(page);
  await expect(page.getByText('Executive Dashboard')).toBeVisible();

  const flows: Array<[string, string]> = [
    ['Orders & Saga', 'Orders & Saga'],
    ['Logistics Fleet', 'Logistics & Telemetry Fleet'],
    ['Finance & Treasury', 'Finance & Stock Control'],
    ['Fiscal & NF-e', 'Brazilian Fiscal & Tax Engine'],
    ['B2C Storefront', 'Catalog Hardware & Devices'],
  ];

  for (const [nav, marker] of flows) {
    await page.getByText(nav, { exact: true }).click();
    await expect(page.getByText(marker).first()).toBeVisible();
  }
});
