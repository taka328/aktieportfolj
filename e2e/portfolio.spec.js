const { test, expect } = require("@playwright/test");

test("API:et svarar med en portfölj", async ({ request }) => {
  const response = await request.get("/api/portfolio");

  expect(response.ok()).toBeTruthy();
  const portfolio = await response.json();
  expect(portfolio.cash).toBeGreaterThan(0);
});

test("startsidan visar portföljen", async ({ page }) => {
  await page.goto("/");

  await expect(
    page.getByRole("heading", { name: "Aktieportfölj" }),
  ).toBeVisible();
  await expect(page.locator("#cash")).toContainText("$");
});

test("man kan inte köpa utan att fylla i en aktie", async ({ page }) => {
  await page.goto("/");
  await page.getByRole("button", { name: "Köp" }).click();

  await expect(page.locator("#message")).toHaveText(
    "Fyll i en aktie och ett antal som är minst 1.",
  );
});

test("man kan inte köpa en aktie som inte finns", async ({ page }) => {
  await page.goto("/");
  await page.locator("#symbol").fill("XXXXX");
  await page.locator("#quantity").fill("1");
  await page.getByRole("button", { name: "Köp" }).click();

  await expect(page.locator("#message")).toHaveText("Aktien hittades inte.");
});
