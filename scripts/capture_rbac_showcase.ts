import puppeteer from 'puppeteer-core';
import path from 'path';

const SCREENSHOT_DIR = path.resolve(__dirname, '../docs/screenshots');

async function wait(ms: number) {
  return new Promise(resolve => setTimeout(resolve, ms));
}

async function main() {
  console.log('Launching headless browser via Brave...');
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
  await wait(5000);

  // 1. Open User Login & Permissions Dialog
  console.log('Opening User Login & Permissions Dialog from Sidebar...');
  await page.mouse.click(120, 150); // Click on permissions trigger under sidebar user
  await wait(2000);

  await page.screenshot({ path: path.join(SCREENSHOT_DIR, '37_rbac_permissions_matrix.png') });
  console.log('[SNAPSHOT] Saved: 37_rbac_permissions_matrix.png');

  // Switch to Profiles Tab
  console.log('Switching to Switch Profile / Login tab...');
  await page.mouse.click(780, 275);
  await wait(1500);

  await page.screenshot({ path: path.join(SCREENSHOT_DIR, '38_rbac_login_profiles_dialog.png') });
  console.log('[SNAPSHOT] Saved: 38_rbac_login_profiles_dialog.png');

  // Close dialog
  await page.keyboard.press('Escape');
  await wait(1000);

  await browser.close();
  console.log('Finished capturing RBAC showcase screenshots!');
}

main().catch(console.error);
