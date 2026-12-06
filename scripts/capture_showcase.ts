import puppeteer from 'puppeteer-core';
import path from 'path';

const SCREENSHOT_DIR = path.resolve(__dirname, '../docs/screenshots');

async function wait(ms: number) {
  return new Promise(resolve => setTimeout(resolve, ms));
}

async function main() {
  console.log('Launching headless browser via Brave at 1920x1080 (DPR 2)...');
  const browser = await puppeteer.launch({
    executablePath: '/usr/bin/brave',
    headless: true,
    args: [
      '--no-sandbox',
      '--disable-setuid-sandbox',
      '--disable-gpu',
      '--window-size=1920,1080',
      '--enable-unsafe-swiftshader'
    ],
    defaultViewport: {
      width: 1920,
      height: 1080,
      deviceScaleFactor: 2
    }
  });

  const page = await browser.newPage();
  console.log('Navigating to http://localhost:8080 ...');
  await page.goto('http://localhost:8080', { waitUntil: 'domcontentloaded', timeout: 15000 });

  console.log('Waiting for Flutter app to settle...');
  await wait(6000);

  const click = async (x: number, y: number, waitMs = 1500) => {
    await page.mouse.click(x, y);
    await wait(waitMs);
  };

  const snap = async (filename: string) => {
    const filePath = path.join(SCREENSHOT_DIR, filename);
    await page.screenshot({ path: filePath, fullPage: false });
    console.log(`[SNAPSHOT] Saved: ${filename}`);
  };

  // --- 1. DARK THEME SUITE ---
  console.log('\n--- CAPTURING DARK THEME ---');
  await snap('01_dashboard_dark.png');

  console.log('Opening PIN dialog on dashboard...');
  await click(1150, 470);
  await snap('02_pin_verification_dark.png');
  await click(1185, 360);
  await wait(1000);

  console.log('Navigating to Logistics Fleet...');
  await click(100, 195);
  await snap('03_fleet_logistics_dark.png');

  console.log('Opening Romaneios & Manifests...');
  await click(1580, 45);
  await snap('04_delivery_manifests_dark.png');
  await click(1285, 230);
  await wait(1000);

  console.log('Opening Fiscal Intake Dialog...');
  await click(1700, 650);
  await snap('05_fiscal_intake_ocr_dark.png');
  await click(1285, 200);
  await wait(1000);

  console.log('Navigating to Fiscal & NF-e...');
  await click(100, 240);
  await snap('06_fiscal_invoices_dark.png');

  console.log('Switching to Annual State Tax Rates tab...');
  await click(1230, 50);
  await snap('07_state_tax_matrix_dark.png');

  console.log('Navigating to Courier Mobile Cockpit...');
  await click(100, 285);
  await snap('08_courier_mobile_cockpit_dark.png');

  // --- Additional Core Screens (Orders, Finance, Real Map) ---
  console.log('\n--- CAPTURING ORDERS & FINANCE SUITE (DARK) ---');
  console.log('Navigating to Orders & Saga...');
  await click(100, 240);
  await snap('15_orders_saga_dark.png');

  console.log('Opening Order Details Saga Modal...');
  await click(500, 420);
  await snap('16_order_details_saga_modal_dark.png');
  await click(1290, 160); // close modal
  await wait(1000);

  console.log('Navigating to Finance & Treasury Hub...');
  await click(100, 320);
  await snap('17_finance_stock_hub_dark.png');

  console.log('Switching to Departmental Budgets Tab...');
  await click(620, 185);
  await snap('18_finance_budgets_dark.png');

  console.log('Switching to Cash Flow & Treasury Projections Tab...');
  await click(1050, 185);
  await wait(1000);
  await snap('25_finance_cash_flow_projections_dark.png');

  console.log('Navigating to Human Resources Operations Hub...');
  await click(100, 360);
  await wait(1000);
  await snap('23_rh_collaborators_dark.png');

  console.log('Switching to RH Contracts & Payroll Ledger Tab...');
  await click(530, 125);
  await wait(1000);
  await snap('24_rh_payroll_contracts_dark.png');

  // --- 2. LIGHT THEME SUITE (PREFERRED DEFAULT) ---
  console.log('\n--- CAPTURING LIGHT THEME (PREFERRED DEFAULT) ---');
  await snap('09_dashboard_white.png');

  console.log('Navigating to Fleet Logistics Command Deck (Light)...');
  await click(100, 280);
  await wait(2000);
  await snap('10_fleet_logistics_white.png');
  await snap('29_digital_twin_3d_white.png');

  console.log('Opening Enterprise Logistics Hubs Dialog in Light Theme...');
  await click(1530, 45); // Enterprise Hubs button
  await wait(1500);
  await snap('32_logistics_hubs_dialog_white.png');
  await page.keyboard.press('Escape');
  await wait(1000);

  console.log('Opening 3D Full Screen Map in Light Theme...');
  await click(1390, 45); // 3D Full Screen Map header button
  await wait(2000);
  await snap('30_digital_twin_3d_fullscreen_white.png');

  console.log('Toggling theme to Dark within 3D Full Screen Map Cockpit...');
  await click(1760, 35); // Top bar theme toggle in fullscreen cockpit
  await wait(2000);
  await snap('31_digital_twin_3d_fullscreen_dark.png');

  console.log('Returning to Split View...');
  await click(1840, 35); // Split View button in fullscreen cockpit
  await wait(2000);
  await snap('03_fleet_logistics_dark.png');

  console.log('Switching to Real Street Map (CartoDB Dark Matter)...');
  await click(1690, 155);
  await wait(1500);
  await snap('19_real_map_sp_dark.png');

  console.log('Activating Map Route Simulation & Traffic Flow Corridors...');
  await click(1750, 205);
  await wait(1500);
  await snap('26_real_map_simulation_active_dark.png');

  console.log('Switching to Real Map in White Theme...');
  await click(1690, 155);
  await wait(1500);
  await snap('22_real_map_sp_white.png');
  await snap('33_real_map_enterprise_hubs_white.png');

  await click(100, 240);
  await snap('20_orders_saga_white.png');

  await click(100, 320);
  await snap('21_finance_stock_hub_white.png');

  console.log('Navigating to RH in White Theme...');
  await click(100, 360);
  await wait(1000);
  await snap('27_rh_collaborators_white.png');

  console.log('\nAll high-resolution showcase screenshots successfully captured!');
  await browser.close();
}

main().catch(console.error);
