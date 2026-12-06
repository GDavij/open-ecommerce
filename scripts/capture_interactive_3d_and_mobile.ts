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

  // Navigate to Logistics
  console.log('Navigating to Logistics Fleet...');
  await page.mouse.click(100, 280);
  await wait(2000);

  // Open 3D Full Screen Map
  console.log('Opening 3D Fullscreen Map...');
  await page.mouse.click(1390, 45);
  await wait(2500);

  // Click on a waypoint chip in the strip (e.g., around x: 200, y: 150)
  console.log('Clicking on waypoint chip to trigger 3D focal lock and inspector card...');
  await page.mouse.click(200, 150);
  await wait(1500);

  await page.screenshot({ path: path.join(SCREENSHOT_DIR, '34_3d_map_interactive_inspection.png') });
  console.log('[SNAPSHOT] Saved: 34_3d_map_interactive_inspection.png');

  // Test Mobile Viewport
  console.log('Resizing to Mobile Viewport (390x844)...');
  await page.setViewport({ width: 390, height: 844, deviceScaleFactor: 2 });
  await wait(2000);
  await page.screenshot({ path: path.join(SCREENSHOT_DIR, '35_3d_map_mobile_screen.png') });
  console.log('[SNAPSHOT] Saved: 35_3d_map_mobile_screen.png');

  // Test Tablet Viewport
  console.log('Resizing to Tablet Viewport (820x1180)...');
  await page.setViewport({ width: 820, height: 1180, deviceScaleFactor: 2 });
  await wait(2000);
  await page.screenshot({ path: path.join(SCREENSHOT_DIR, '36_3d_map_tablet_screen.png') });
  console.log('[SNAPSHOT] Saved: 36_3d_map_tablet_screen.png');

  await browser.close();
  console.log('Finished capturing interactive and responsive evidence!');
}

main().catch(console.error);
