import { test, expect } from '@playwright/test';

test('E2E test 1', async ({ page }) => {
  await page.goto('http://localhost:3000');
  expect(page.url()).toContain('localhost');
});
